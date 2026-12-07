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
       client.BaseAddress = CreateBaseUri(options.BaseUrl, "https://router.project-osrm.org/");
       client.DefaultRequestHeaders.Accept.ParseAdd("application/json");
       client.DefaultRequestHeaders.UserAgent.ParseAdd("TripPlannerApp/1.0");
   });

        services.AddHttpClient<IWeatherService, WeatherService>((sp, client) =>
        {
            var options = sp.GetRequiredService<IOptions<OpenMeteoSettings>>().Value;
            client.BaseAddress = CreateBaseUri(options.BaseUrl, "https://api.open-meteo.com/");
        });

        services.AddHttpClient<IPlacesService, GooglePlacesService>((sp, client) =>
        {
            var options = sp.GetRequiredService<IOptions<GoogleMapSettings>>().Value;
            client.BaseAddress = CreateBaseUri(options.BaseUrl, "https://places.googleapis.com/v1/");
        });

// services.AddHttpClient<IPlacesService, OverpassService>((sp, client) =>
//         {
//             var options = sp.GetRequiredService<IOptions<OverpassSettings>>().Value;
//             client.BaseAddress = new Uri(options.OverpassApiUrl);
//         });

         services.AddScoped<ITransportationRepository, TransportationRepository>();

        return services;
    }

    private static Uri CreateBaseUri(string? configuredBaseUrl, string fallbackBaseUrl)
    {
        var baseUrl = string.IsNullOrWhiteSpace(configuredBaseUrl)
            ? fallbackBaseUrl
            : configuredBaseUrl.Trim();

        if (!baseUrl.EndsWith('/'))
        {
            baseUrl += '/';
        }

        return new Uri(baseUrl, UriKind.Absolute);
    }
}