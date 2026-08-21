using MediatR;
using TripPlannerApp.Application.Features.Trip.Dto;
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
    string NearbyPlaceType,
    VehicleType TransportationType  
):IRequest<TripPlanResult>; 