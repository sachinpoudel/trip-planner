using TripPlannerApp.Domain.Entites;

namespace TripPlannerApp.Application.Abstractions.Services;
public interface IRouteService
{
    Task<Route?> GetRouteAsync(Location start, Location end, CancellationToken cancellationToken = default);
}