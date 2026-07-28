using TripPlannerApp.Domain.Entites;
using TripPlannerApp.Domain.Enums;

namespace TripPlannerApp.Application.Abstractions.Repositories;


public interface ITransportationRepository
{
    Task<Transportation?> GetTransportationByTypeAsync(VehicleType VehicleType);
    Task<Transportation?> GetTransportationByIdAsync(Guid transportationId);
}