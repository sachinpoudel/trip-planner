using Microsoft.Extensions.DependencyInjection;
using TripPlannerApp.Application.Common;
namespace TripPlannerApp.Application.Extensions;

public static class ApplicationExtension
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
     
        services.AddScoped<CostEstimationService>();
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(ApplicationExtension).Assembly));
        
        return services;
    }
}