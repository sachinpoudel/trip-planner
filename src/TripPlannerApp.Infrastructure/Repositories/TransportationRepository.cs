using TripPlannerApp.Application.Abstractions.Repositories;
using TripPlannerApp.Domain.Entites;
using TripPlannerApp.Domain.Enums;
using TripPlannerApp.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace TripPlannerApp.Infrastructure.Respositories;

public class TransportationRepository(ApplicationContext context) : ITransportationRepository
{
    public async Task<Transportation?> GetTransportationByIdAsync(Guid transportationId)
    {
        return await context.Set<Transportation>().FindAsync(transportationId);
    }

    public async Task<Transportation?> GetTransportationByTypeAsync(VehicleType vehicleType)
    {
        return await context.Transportations.FirstOrDefaultAsync(t => t.VehicleType == vehicleType);
    }
}

