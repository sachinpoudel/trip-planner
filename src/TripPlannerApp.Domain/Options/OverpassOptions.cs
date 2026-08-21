namespace TripPlannerApp.Domain.Options;


public class OverpassSettings
{
    public  const string SectionName = "OverpassSettings";
    public string OverpassApiUrl { get; set; } = string.Empty;
}