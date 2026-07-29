using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using TripPlannerApp.Application.Abstractions.Services;
using TripPlannerApp.Domain.Entites;
using TripPlannerApp.Infrastructure.External.Osrm;

namespace TripPlannerApp.Infrastructure.Services.OsrmMap;


public class OsrmRoutingService(HttpClient httpClient, ILogger<OsrmRoutingService> logger) : IRouteService
{



    public async Task<Route?> GetRouteAsync(Location start, Location end, CancellationToken cancellationToken = default)
    {
        var uri = $"route/v1/driving/{start.Longitude},{start.Latitude};{end.Longitude},{end.Latitude}?overview=full";
        var response = await httpClient.GetFromJsonAsync<OsrmResponse>(uri, cancellationToken);

        logger.LogInformation($"OSRM Response: {response}");
        // var Serilize = JsonSerializer.Deserialize<OsrmResponse>(JsonSerializer.Serialize(response));

        if (response is null || response.Routes is null)
        {
            throw new InvalidOperationException("Unable to calculate a route for the requested trip.");
        }

        var leg = response.Routes.FirstOrDefault();
      
        if (leg is null)
        {
            throw new InvalidOperationException("No route found in the OSRM response.");
        }

        return new Route(
            start: start,
            end: end,
            pollyline: leg.Polyline,
      
            distanceKm: leg.DistanceMeters / 1000.0,
            durationTime: DateTime.UtcNow.AddSeconds(leg.DurationSeconds)
        );
    }
}
