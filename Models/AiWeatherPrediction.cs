namespace PakistanTourPlanner.Models;

public class AiWeatherPrediction
{
    public string LocationName { get; set; } = "";
    public string MonthName { get; set; } = "";
    public int Month { get; set; }

    public string Summary { get; set; } = "";           // 1-line headline
    public string TemperatureOutlook { get; set; } = "";
    public string PrecipitationOutlook { get; set; } = "";
    public string RoadAccessOutlook { get; set; } = "";
    public string CrowdOutlook { get; set; } = "";
    public string TravelRecommendation { get; set; } = "";
    public string PackingTips { get; set; } = "";
    public int PredictedRating { get; set; }            // 1-5
    public string RiskLevel { get; set; } = "";         // Low / Moderate / High
    public bool IsFromCache { get; set; }
    public bool HasError { get; set; }
    public string ErrorMessage { get; set; } = "";
}
