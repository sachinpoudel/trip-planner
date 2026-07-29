namespace TripPlannerApp.Domain.Options;


public class OsrmMapSettings {
public const string SectionName = "OsrmMapSettings";
    public string BaseUrl { get; set; } = "https://router.project-osrm.org/";
}