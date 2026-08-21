using TripPlannerApp.Application.Abstractions.Services;
using TripPlannerApp.Domain.Entites;

namespace TripPlannerApp.Application.Features.Trip.Dto;

public record TripPlanResult(
    LocationDto Start,
    LocationDto End,
    double DistanceKm,
    int EstimatedDurationMinutes,
    string? PolylineEncoded,
 WeatherForecastResult Weather,

IReadOnlyList<NearbyPlaceResult> NearbyAttractions,
    CostEstimateDto Cost
);
