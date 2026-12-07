using TripPlanner.App.Domain.Entites;
using TripPlannerApp.Domain.Entites;

namespace TripPlannerApp.Application.Abstractions.Services;


public interface IPlacesService
{
      Task<PlaceDetailsResult?> GetPlaceDetailsAsync(string placeQuery, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<NearbyPlaceResult>> GetNearbyPlacesAsync(double latitude, double longitude, PlaceCategory placeType, CancellationToken cancellationToken = default);
}
public record NearbyPlaceResult(
    string PlaceId,
    string Name,
    string Vicinity,
    double Latitude,
    double Longitude,
    double? Rating,
    string PrimaryType);
public record PlaceDetailsResult(
    string PlaceId,
    string Name,
    string FormattedAddress,
    double Latitude,
    double Longitude,
    double? Rating,
    int? UserRatingCount);