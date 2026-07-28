using System.Net.Http.Json;
using TripPlannerApp.Application.Abstractions.Services;
using TripPlannerApp.Domain.Entites;
using TripPlannerApp.Infrastructure.External.Osrm;

namespace TripPlannerApp.Infrastructure.Services.OsrmMap;


public class OsrmRoutingService(HttpClient httpClient) : IRouteService
{



    public async Task<Route?> GetRouteAsync(Location start, Location end, CancellationToken cancellationToken = default)
    {
        var uri = $"route/v1/driving/{start.Longitude},{start.Latitude};{end.Longitude},{end.Latitude}?overview=full&geometries=geojson";
        var response = await httpClient.GetFromJsonAsync<OsrmResponse>(uri, cancellationToken); 


         var leg = response!.Routes.First();

        return new Route(
            start: leg.Start,
            end: leg.End,
            distanceKm: leg.DistanceKm,
            durationTime: DateTime.UtcNow.AddSeconds(leg.Duration),
            pollyline: leg.Polyline
        );
    }
}