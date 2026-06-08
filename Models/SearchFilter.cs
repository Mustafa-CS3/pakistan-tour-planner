namespace PakistanTourPlanner.Models;

public class SearchFilter
{
    public string? WeatherType { get; set; }
    public bool? WantSunny { get; set; }
    public bool? WantCloudy { get; set; }
    public bool? WantCold { get; set; }
    public bool? WantRain { get; set; }
    public bool? WantHumid { get; set; }

    public string? RoadCondition { get; set; }
    public string? CrowdLevel { get; set; }
    public bool? Car4x4Only { get; set; }
    public bool? AccessibleByCar { get; set; }
    public bool? TrekAvailable { get; set; }

    public string? Province { get; set; }
    public string? LandscapeType { get; set; }
    public string? BestFor { get; set; }
    public string? TrekDifficulty { get; set; }

    public int? MaxDistanceKm { get; set; }
    public int? MaxTempC { get; set; }
    public int? MinTempC { get; set; }

    public string? SearchText { get; set; }
    public string? SortBy { get; set; } = "Distance";

    public int? Month { get; set; }  // null = any month; 1–12 = specific month
}
