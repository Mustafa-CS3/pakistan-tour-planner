using System.Collections.Concurrent;
using System.Text.Json;
using Anthropic.SDK;
using Anthropic.SDK.Constants;
using Anthropic.SDK.Messaging;
using PakistanTourPlanner.Models;

namespace PakistanTourPlanner.Services;

public class AiWeatherService
{
    private readonly AnthropicClient _client;
    private static readonly ConcurrentDictionary<string, AiWeatherPrediction> _cache = new();

    public AiWeatherService(IConfiguration config)
    {
        var apiKey = config["Anthropic:ApiKey"] ?? "";
        _client = new AnthropicClient(apiKey);
    }

    public async Task<AiWeatherPrediction> PredictAsync(Location location, int month)
    {
        var cacheKey = $"{location.Id}:{month}";
        if (_cache.TryGetValue(cacheKey, out var cached))
        {
            cached.IsFromCache = true;
            return cached;
        }

        try
        {
            var prediction = await CallClaudeAsync(location, month);
            _cache[cacheKey] = prediction;
            return prediction;
        }
        catch (Exception ex)
        {
            return new AiWeatherPrediction
            {
                LocationName = location.Name,
                Month = month,
                MonthName = new DateTime(2024, month, 1).ToString("MMMM"),
                HasError = true,
                ErrorMessage = ex.Message
            };
        }
    }

    private async Task<AiWeatherPrediction> CallClaudeAsync(Location location, int month)
    {
        var monthName = new DateTime(2024, month, 1).ToString("MMMM");
        var historicalData = BuildHistoricalSummary(location);

        var jsonSchema =
            "{\n" +
            "  \"Summary\": \"one-sentence weather headline\",\n" +
            "  \"TemperatureOutlook\": \"expected temperature range and feel\",\n" +
            "  \"PrecipitationOutlook\": \"rain/snow/dry conditions expected\",\n" +
            "  \"RoadAccessOutlook\": \"road and access conditions prediction\",\n" +
            "  \"CrowdOutlook\": \"expected crowd levels and tourism activity\",\n" +
            "  \"TravelRecommendation\": \"2-3 sentences on whether to visit and what to expect\",\n" +
            "  \"PackingTips\": \"comma-separated list of 4-5 packing items for this month\",\n" +
            "  \"PredictedRating\": 3,\n" +
            "  \"RiskLevel\": \"Low or Moderate or High\"\n" +
            "}";

        var promptText =
            $"You are a Pakistan travel weather expert. Based on the historical monthly weather records below for " +
            $"{location.Name} ({location.Region}, {location.Province}, altitude {(int)location.Altitude}m), " +
            $"predict the expected conditions for {monthName}.\n\n" +
            $"HISTORICAL MONTHLY RECORDS:\n{historicalData}\n\n" +
            $"Respond ONLY with a valid JSON object — no markdown fences, no extra text — matching this structure:\n" +
            jsonSchema;

        var messages = new List<Message>
        {
            new Message
            {
                Role = RoleType.User,
                Content = new List<ContentBase> { new TextContent { Text = promptText } }
            }
        };

        var request = new MessageParameters
        {
            Model = AnthropicModels.Claude3Haiku,
            MaxTokens = 700,
            Messages = messages
        };

        var response = await _client.Messages.GetClaudeMessageAsync(request);

        var raw = "";
        foreach (var block in response.Content)
        {
            if (block is TextContent tc) { raw = tc.Text ?? ""; break; }
        }

        // Strip markdown code fences if model wraps anyway
        raw = raw.Trim();
        if (raw.StartsWith("```"))
        {
            var lines = raw.Split('\n').ToList();
            lines.RemoveAt(0);
            var last = lines.FindLastIndex(l => l.TrimStart().StartsWith("```"));
            if (last >= 0) lines.RemoveAt(last);
            raw = string.Join('\n', lines).Trim();
        }

        var doc = JsonDocument.Parse(raw).RootElement;

        return new AiWeatherPrediction
        {
            LocationName         = location.Name,
            Month                = month,
            MonthName            = monthName,
            Summary              = doc.GetStr("Summary"),
            TemperatureOutlook   = doc.GetStr("TemperatureOutlook"),
            PrecipitationOutlook = doc.GetStr("PrecipitationOutlook"),
            RoadAccessOutlook    = doc.GetStr("RoadAccessOutlook"),
            CrowdOutlook         = doc.GetStr("CrowdOutlook"),
            TravelRecommendation = doc.GetStr("TravelRecommendation"),
            PackingTips          = doc.GetStr("PackingTips"),
            PredictedRating      = doc.TryGetProperty("PredictedRating", out var r) ? r.GetInt32() : 3,
            RiskLevel            = doc.GetStr("RiskLevel"),
            IsFromCache          = false
        };
    }

    private static string BuildHistoricalSummary(Location location) =>
        string.Join("\n", location.MonthlyWeathers
            .OrderBy(m => m.Month)
            .Select(m =>
                $"{m.MonthName}: {m.AvgTempC}°C | {m.WeatherDescription} | " +
                $"Crowd:{m.CrowdLevel} | Rain:{m.HasRain} | Cold:{m.IsCold} | " +
                $"Road:{(m.RoadOpen ? "Open" : "CLOSED")} | Rating:{m.RecommendedRating}/5 | {m.MonthNote}"));
}

internal static class JsonElementExtensions
{
    public static string GetStr(this JsonElement el, string prop) =>
        el.TryGetProperty(prop, out var v) ? v.GetString() ?? "" : "";
}
