namespace PakistanTourPlanner.Models;

public class Location
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Region { get; set; } = "";
    public string Province { get; set; } = "";
    public string Description { get; set; } = "";
    public string ImageUrl { get; set; } = "";

    // Weather characteristics
    public string WeatherType { get; set; } = ""; // Sunny, Cloudy, Rainy, Snowy, Mixed
    public int AvgTemperatureJune { get; set; }    // Celsius
    public bool IsHumid { get; set; }
    public bool IsCold { get; set; }
    public bool HasRainInJune { get; set; }
    public bool IsSunnyInJune { get; set; }
    public bool IsCloudyInJune { get; set; }

    // Road & Access
    public string RoadCondition { get; set; } = ""; // Excellent, Good, Fair, Rough, Off-Road
    public bool Accessible4x4Only { get; set; }
    public bool AccessibleByCar { get; set; }
    public bool AccessibleByBike { get; set; }
    public bool AccessibleOnFoot { get; set; }

    // Crowd
    public string CrowdLevel { get; set; } = ""; // Solitary, Low, Moderate, High, Very High

    // Travel from Islamabad
    public int DistanceFromIslamabadKm { get; set; }
    public string DriveTimeFromIslamabad { get; set; } = "";
    public string TrekDifficulty { get; set; } = ""; // Easy, Moderate, Hard, Expert
    public string TrekDurationHours { get; set; } = "";

    // Nature type
    public string LandscapeType { get; set; } = ""; // Valley, Lake, Waterfall, Meadow, Mountain, River, Forest
    public double Altitude { get; set; }            // meters above sea level
    public string BestFor { get; set; } = "";       // Families, Couples, Solo, Adventure, Photography
    public string NearestCity { get; set; } = "";
    public string TipsForJune { get; set; } = "";

    public bool IsActive { get; set; } = true;

    public ICollection<LocationImage> Images { get; set; } = new List<LocationImage>();
    public ICollection<MonthlyWeather> MonthlyWeathers { get; set; } = new List<MonthlyWeather>();
}
