using MediatR;
using TripPlannerApp.Application.Features.Trip.Dto;
using TripPlanner.App.Domain.Entites;
using TripPlannerApp.Domain.Entites;
using TripPlannerApp.Domain.Enums;

namespace TripPlannerApp.Application.Features.Trip.Queries;


public record TripQuery(
    double StartLatitude,
    double StartLongitude,
    string? StartName,
    double EndLatitude,
    double EndLongitude,
    string? EndName,
    int PeopleCount,
    PlaceCategory NearbyPlaceType,
    VehicleType TransportationType  
):IRequest<TripPlanResult>; 