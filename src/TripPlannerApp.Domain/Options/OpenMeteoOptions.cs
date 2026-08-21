namespace TripPlannerApp.Domain.Options;


public class OpenMeteoSettings {
public const string SectionName = "OpenMeteoSettings";
     public string BaseUrl { get; set; } = string.Empty;
}