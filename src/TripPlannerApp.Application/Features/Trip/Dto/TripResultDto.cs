namespace TripPlannerApp.Application.Features.Trip.Dto;

public record TripPlanResult(
    LocationDto Start,
    LocationDto End,
    double DistanceKm,
    int EstimatedDurationMinutes,
    string? PolylineEncoded,
   
    CostEstimateDto Cost
);
