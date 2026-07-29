using System.Text.Json.Serialization;
using TripPlannerApp.Domain.Entites;

namespace TripPlannerApp.Infrastructure.External.Osrm;


public record OsrmResponse
{
    public string Code { get; set; } = string.Empty;
    public List<OsrmRoute> Routes { get; set; } = new();
}

public class OsrmRoute
{
    [JsonPropertyName("distance")]
    public double DistanceMeters { get; set; }

    [JsonPropertyName("duration")]
    public double DurationSeconds { get; set; }

    [JsonPropertyName("geometry")]
    public string Polyline { get; set; } = string.Empty;
}
