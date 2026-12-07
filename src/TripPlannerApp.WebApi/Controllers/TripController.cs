using MediatR;
using Microsoft.AspNetCore.Mvc;
using TripPlannerApp.Application.Features.Trip.Dto;
using TripPlannerApp.Application.Features.Trip.Queries;
using TripPlanner.App.Domain.Entites;
using TripPlannerApp.Domain.Enums;

namespace TripPlannerApp.WebApi.Controllers;

[ApiController]
[Route("api/trips")]
public class TripsController : ControllerBase
{
    private readonly IMediator _mediator;

    public TripsController(IMediator mediator) => _mediator = mediator;

    [HttpGet("plan")]
    public async Task<ActionResult<TripPlanResult>> PlanTrip(
        [FromQuery] double startLat, [FromQuery] double startLng, [FromQuery] string? startName,
        [FromQuery] double endLat, [FromQuery] double endLng, [FromQuery] string? endName,
        [FromQuery] VehicleType vehicleType ,[FromQuery] PlaceCategory nearbyPlaceType,  [FromQuery] int peopleCount,
        CancellationToken ct)
    {
        var query = new TripQuery(startLat, startLng, startName, endLat, endLng, endName, peopleCount, nearbyPlaceType,  vehicleType);
        var result = await _mediator.Send(query, ct);
        return Ok(result);
    }
}