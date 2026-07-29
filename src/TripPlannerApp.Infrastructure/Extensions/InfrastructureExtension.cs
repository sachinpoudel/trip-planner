using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using TripPlannerApp.Application.Abstractions.Repositories;
using TripPlannerApp.Application.Abstractions.Services;
using TripPlannerApp.Domain.Options;
using TripPlannerApp.Infrastructure.Respositories;
using TripPlannerApp.Infrastructure.Services.OpenWeather;
using TripPlannerApp.Infrastructure.Services.OsrmMap;

namespace TripPlannerApp.Infrastructure.Extensions;


public static class InfrastructureExtension
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddHttpClient<IRouteService, OsrmRoutingService>((sp,client) =>
   {
      var options = sp.GetRequiredService<IOptions<OsrmMapSettings>>().Value;
      client.BaseAddress = new Uri(options.BaseUrl);
   });

        services.AddHttpClient<IWeatherService, WeatherService>((sp, client) =>
        {
            var options = sp.GetRequiredService<IOptions<OpenMeteoSettings>>().Value;
            client.BaseAddress = new Uri(options.BaseUrl);
        });



        
        services.AddScoped<ITransportationRepository, TransportationRepository>();
   
        return services;
    }
}