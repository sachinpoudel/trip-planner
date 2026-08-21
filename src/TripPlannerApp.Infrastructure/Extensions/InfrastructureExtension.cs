using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using TripPlannerApp.Application.Abstractions.Repositories;
using TripPlannerApp.Application.Abstractions.Services;
using TripPlannerApp.Domain.Options;
using TripPlannerApp.Infrastructure.Respositories;
using TripPlannerApp.Infrastructure.Services.GoogleMap;
using TripPlannerApp.Infrastructure.Services.OpenWeather;
using TripPlannerApp.Infrastructure.Services.OsrmMap;
// using TripPlannerApp.Infrastructure.Services.Overpass;

namespace TripPlannerApp.Infrastructure.Extensions;


public static class InfrastructureExtension
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddHttpClient<IRouteService, OsrmRoutingService>((sp, client) =>
   {
       var options = sp.GetRequiredService<IOptions<OsrmMapSettings>>().Value;
       client.BaseAddress = new Uri(options.BaseUrl);
   });

        services.AddHttpClient<IWeatherService, WeatherService>((sp, client) =>
        {
            var options = sp.GetRequiredService<IOptions<OpenMeteoSettings>>().Value;
            client.BaseAddress = new Uri(options.BaseUrl);
        });

        services.AddHttpClient<IPlacesService, GooglePlacesService>((sp, client) =>
        {
            var options = sp.GetRequiredService<IOptions<GoogleMapSettings>>().Value;
            client.BaseAddress = new Uri(options.BaseUrl);
        });

// services.AddHttpClient<IPlacesService, OverpassService>((sp, client) =>
//         {
//             var options = sp.GetRequiredService<IOptions<OverpassSettings>>().Value;
//             client.BaseAddress = new Uri(options.OverpassApiUrl);
//         });

         services.AddScoped<ITransportationRepository, TransportationRepository>();

        return services;
    }
}