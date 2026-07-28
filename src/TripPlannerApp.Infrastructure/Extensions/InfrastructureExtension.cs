using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TripPlannerApp.Application.Abstractions.Repositories;
using TripPlannerApp.Application.Abstractions.Services;
using TripPlannerApp.Infrastructure.Respositories;
using TripPlannerApp.Infrastructure.Services.OsrmMap;

namespace TripPlannerApp.Infrastructure.Extensions;


public static class InfrastructureExtension
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
     services.AddHttpClient<IRouteService, OsrmRoutingService>(client =>
{
    client.BaseAddress = new Uri("https://router.project-osrm.org/");
});
        services.AddScoped<ITransportationRepository, TransportationRepository>();
    //    services.AddDatabase(); 
        return services;
    }
}