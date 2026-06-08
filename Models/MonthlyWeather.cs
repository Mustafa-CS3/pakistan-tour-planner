namespace PakistanTourPlanner.Models;

public class MonthlyWeather
{
    public int Id { get; set; }
    public int LocationId { get; set; }

    public int Month { get; set; }       // 1–12
    public string MonthName { get; set; } = "";

    public int AvgTempC { get; set; }
    public string WeatherDescription { get; set; } = "";

    public bool IsSunny { get; set; }
    public bool IsCloudy { get; set; }
    public bool HasRain { get; set; }
    public bool IsCold { get; set; }
    public bool IsHumid { get; set; }

    public string CrowdLevel { get; set; } = "";   // Solitary / Low / Moderate / High / Very High
    public bool RoadOpen { get; set; }
    public int RecommendedRating { get; set; }     // 1–5
    public string MonthNote { get; set; } = "";

    // Navigation
    public Location Location { get; set; } = null!;
}
