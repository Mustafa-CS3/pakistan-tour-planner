using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PakistanTourPlanner.Data;
using PakistanTourPlanner.Models;
using PakistanTourPlanner.Services;

namespace PakistanTourPlanner.Controllers;

public class LocationController : Controller
{
    private readonly AppDbContext _db;
    private readonly AiWeatherService _aiWeather;

    public LocationController(AppDbContext db, AiWeatherService aiWeather)
    {
        _db = db;
        _aiWeather = aiWeather;
    }

    public async Task<IActionResult> Index(SearchFilter filter)
    {
        var query = _db.Locations.Where(l => l.IsActive);

        if (!string.IsNullOrWhiteSpace(filter.SearchText))
        {
            var s = filter.SearchText.ToLower();
            query = query.Where(l =>
                l.Name.ToLower().Contains(s) ||
                l.Region.ToLower().Contains(s) ||
                l.Province.ToLower().Contains(s) ||
                l.Description.ToLower().Contains(s) ||
                l.NearestCity.ToLower().Contains(s));
        }

        if (!string.IsNullOrWhiteSpace(filter.Province))
            query = query.Where(l => l.Province == filter.Province);

        if (!string.IsNullOrWhiteSpace(filter.LandscapeType))
            query = query.Where(l => l.LandscapeType == filter.LandscapeType);

        if (!string.IsNullOrWhiteSpace(filter.CrowdLevel))
            query = query.Where(l => l.CrowdLevel == filter.CrowdLevel);

        if (!string.IsNullOrWhiteSpace(filter.RoadCondition))
            query = query.Where(l => l.RoadCondition == filter.RoadCondition);

        if (!string.IsNullOrWhiteSpace(filter.TrekDifficulty))
            query = query.Where(l => l.TrekDifficulty == filter.TrekDifficulty);

        if (!string.IsNullOrWhiteSpace(filter.BestFor))
            query = query.Where(l => l.BestFor.Contains(filter.BestFor));

        if (filter.WantSunny == true)
            query = query.Where(l => l.IsSunnyInJune);

        if (filter.WantCloudy == true)
            query = query.Where(l => l.IsCloudyInJune);

        if (filter.WantCold == true)
            query = query.Where(l => l.IsCold);

        if (filter.WantRain == true)
            query = query.Where(l => l.HasRainInJune);

        if (filter.WantHumid == true)
            query = query.Where(l => l.IsHumid);

        if (filter.AccessibleByCar == true)
            query = query.Where(l => l.AccessibleByCar);

        if (filter.Car4x4Only == true)
            query = query.Where(l => l.Accessible4x4Only);

        if (filter.TrekAvailable == true)
            query = query.Where(l => l.AccessibleOnFoot);

        if (filter.MaxDistanceKm.HasValue)
            query = query.Where(l => l.DistanceFromIslamabadKm <= filter.MaxDistanceKm.Value);

        if (filter.MaxTempC.HasValue)
            query = query.Where(l => l.AvgTemperatureJune <= filter.MaxTempC.Value);

        if (filter.MinTempC.HasValue)
            query = query.Where(l => l.AvgTemperatureJune >= filter.MinTempC.Value);

        // Filter by month: exclude locations where road is closed that month
        if (filter.Month.HasValue)
        {
            var m = filter.Month.Value;
            var closedIds = await _db.MonthlyWeathers
                .Where(mw => mw.Month == m && !mw.RoadOpen)
                .Select(mw => mw.LocationId)
                .ToListAsync();
            if (closedIds.Count > 0)
                query = query.Where(l => !closedIds.Contains(l.Id));
        }

        // Eager load cover image for listing cards
        query = query.Include(l => l.Images.Where(i => i.IsCover));

        var locations = filter.SortBy switch
        {
            "Distance"    => await query.OrderBy(l => l.DistanceFromIslamabadKm).ToListAsync(),
            "Temperature" => await query.OrderBy(l => l.AvgTemperatureJune).ToListAsync(),
            "Altitude"    => await query.OrderByDescending(l => l.Altitude).ToListAsync(),
            "Name"        => await query.OrderBy(l => l.Name).ToListAsync(),
            "Crowd"       => await query.OrderBy(l => l.CrowdLevel).ToListAsync(),
            _             => await query.OrderBy(l => l.DistanceFromIslamabadKm).ToListAsync()
        };

        // Build per-location monthly weather dictionary for the selected month
        Dictionary<int, MonthlyWeather>? monthWeathers = null;
        if (filter.Month.HasValue)
        {
            var m = filter.Month.Value;
            var locationIds = locations.Select(l => l.Id).ToList();
            monthWeathers = await _db.MonthlyWeathers
                .Where(mw => mw.Month == m && locationIds.Contains(mw.LocationId))
                .ToDictionaryAsync(mw => mw.LocationId);
        }

        ViewBag.Filter = filter;
        ViewBag.TotalCount = locations.Count;
        ViewBag.Provinces = await _db.Locations.Select(l => l.Province).Distinct().OrderBy(x => x).ToListAsync();
        ViewBag.LandscapeTypes = await _db.Locations.Select(l => l.LandscapeType).Distinct().OrderBy(x => x).ToListAsync();
        ViewBag.SelectedMonthWeathers = monthWeathers;

        return View(locations);
    }

    public async Task<IActionResult> Detail(int id, int? month)
    {
        var location = await _db.Locations
            .Include(l => l.Images.OrderBy(i => i.SortOrder))
            .Include(l => l.MonthlyWeathers.OrderBy(m => m.Month))
            .FirstOrDefaultAsync(l => l.Id == id);
        if (location == null) return NotFound();

        int highlightMonth = month ?? DateTime.Now.Month;
        ViewBag.HighlightMonth = highlightMonth;

        // AI weather prediction (cached after first call)
        var prediction = await _aiWeather.PredictAsync(location, highlightMonth);
        ViewBag.AiPrediction = prediction;

        return View(location);
    }

    // AJAX endpoint — called from detail page month selector without full reload
    [HttpGet]
    public async Task<IActionResult> AiPredict(int id, int month)
    {
        var location = await _db.Locations
            .Include(l => l.MonthlyWeathers)
            .FirstOrDefaultAsync(l => l.Id == id);
        if (location == null) return NotFound();

        var prediction = await _aiWeather.PredictAsync(location, month);
        return Json(prediction);
    }
}
