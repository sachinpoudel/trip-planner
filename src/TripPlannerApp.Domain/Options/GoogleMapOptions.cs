namespace TripPlannerApp.Domain.Options;


public class GoogleMapSettings
{
    public const string SectionName = "GoogleMapSettings";
    public string ApiKey { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = string.Empty;
}
