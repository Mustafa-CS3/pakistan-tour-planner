namespace PakistanTourPlanner.Models;

public class LocationImage
{
    public int Id { get; set; }
    public int LocationId { get; set; }
    public Location Location { get; set; } = null!;

    public string Url { get; set; } = "";
    public string Caption { get; set; } = "";
    public string Category { get; set; } = ""; // Landscape, Weather, Road, Trek, Hotel, Market
    public bool IsCover { get; set; }           // shown on listing card
    public int SortOrder { get; set; }
}
