// using System.Net.Http.Json;
// using TripPlanner.App.Domain.Entites;
// using TripPlannerApp.Application.Abstractions.Services;
// using TripPlannerApp.Domain.Entites;
// using TripPlannerApp.Infrastructure.External.Overpass;

// namespace TripPlannerApp.Infrastructure.Services.Overpass;


// public class OverpassService(HttpClient httpClient) : IPlacesService
// {
//     public async Task<NearbyPlacesResult> GetNearbyPlacesAsync(Location location, IReadOnlyList<PlaceCategory> categories, int radiusMeter = 5000, CancellationToken cancellationToken = default)
//     {
//        var query = BuildOverpassQuery.BuildQuery(location.Latitude, location.Longitude , radiusMeter, categories);

//           var content = new FormUrlEncodedContent(new[]
//     {
//         new KeyValuePair<string, string>("data", query)
//     });
// try
// {
//     var response = await httpClient.PostAsync("interpreter", content, cancellationToken);
//     response.EnsureSuccessStatusCode();

//     //   var result = await response.Content.ReadFromJsonAsync<OverpassResponse>(cancellationToken: cancellationToken);
//         // if (result?.Elements is null) return Array.Empty<NearbyPlaceResult>();
// // 
//         // return result.Elements
//             // .Where(e => e.Tags is not null && e.Tags.ContainsKey("name")) // skip unnamed nodes, they're mostly noise
//             // .Select(MapToNearbyPlaceResult)
//             // .ToList();
// }
// catch (System.Exception)
// {
    
//     throw;
// }
//     }

//     public Task<PlaceDetailsResult> GetPlaceDetailsAsync(string placeId, CancellationToken cancellationToken = default)
//     {
//         throw new NotImplementedException();
//     }
// }