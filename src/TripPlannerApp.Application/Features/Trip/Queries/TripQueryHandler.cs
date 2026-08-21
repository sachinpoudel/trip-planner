using MediatR;
using TripPlannerApp.Application.Abstractions.Repositories;
using TripPlannerApp.Application.Abstractions.Services;
using TripPlannerApp.Application.Common;
using TripPlannerApp.Application.Features.Trip.Dto;
using TripPlannerApp.Domain.Entites;

namespace TripPlannerApp.Application.Features.Trip.Queries;

public class TripQueryHandler(
    IRouteService routeService,
    ITransportationRepository transportationRepository,
     IWeatherService weatherService,
     IPlacesService placesService,
    CostEstimationService costEstimationService) : IRequestHandler<TripQuery, TripPlanResult>
{
    public async Task<TripPlanResult> Handle(TripQuery request, CancellationToken cancellationToken)
    {
        var start = new Location(request.StartLatitude, request.StartLongitude, request.StartName);
        var end = new Location(request.EndLatitude, request.EndLongitude, request.EndName);

        var routeResult = await routeService.GetRouteAsync(start, end, cancellationToken)
            ?? throw new InvalidOperationException("Unable to calculate a route for the requested trip.");

        var transportation = await transportationRepository.GetTransportationByTypeAsync(request.TransportationType)
            ?? throw new InvalidOperationException($"No transportation found for vehicle type '{request.TransportationType}'.");

        var weatherInfo = await weatherService.GetForecastAsync(end, cancellationToken)
                    ?? throw new InvalidOperationException("Unable to retrieve weather information for the starting location.");

        var nearbyPlaces = await placesService.GetNearbyPlacesAsync(end.Latitude, end.Longitude, request.NearbyPlaceType, cancellationToken);
                    
        var costEstimate = costEstimationService.CalculateCost(
            routeResult.DistanceKm,
            transportation,
            request.PeopleCount,
            fuelPricePerLitre: 180m); 

        var estimatedDurationMinutes = routeResult.DurationTime > DateTime.UtcNow
            ? (int)Math.Ceiling((routeResult.DurationTime - DateTime.UtcNow).TotalMinutes)
            : 0;

        return new TripPlanResult(
            Start: new LocationDto(start.Latitude, start.Longitude, start.Name),
            End: new LocationDto(end.Latitude, end.Longitude, end.Name),
            DistanceKm: routeResult.DistanceKm,
            EstimatedDurationMinutes: estimatedDurationMinutes,
            PolylineEncoded: routeResult.Pollyline,
            Weather: weatherInfo,
            NearbyAttractions: nearbyPlaces,
            Cost: new CostEstimateDto(costEstimate.FuelCost, costEstimate.TotalTripCost, costEstimate.CostPerPerson)
        );
    }
}
