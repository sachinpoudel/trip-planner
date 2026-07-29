using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TripPlannerApp.Application.Abstractions.Services;
using TripPlannerApp.Application.Common;
using TripPlannerApp.Domain.Entites;
using TripPlannerApp.Domain.Options;
using TripPlannerApp.Infrastructure.External.OpenWeather;

namespace TripPlannerApp.Infrastructure.Services.OpenWeather;

public class WeatherService(HttpClient httpClient,ILogger<WeatherService> logger, IOptions<OpenMeteoSettings> options) : IWeatherService
{
    public async Task<WeatherForecastResult> GetForecastAsync(Location location, CancellationToken ct = default)
    {
        // var uri = $"v1/forecast?latitude={location.Latitude}&longitude={location.Longitude}&daily=weather_code,temperature_2m_min,temperature_2m_max&hourly=temperature_2m,relative_humidity_2m,rain,snowfall,cloud_cover_high,cloud_cover_mid,cloud_cover_low,weather_code,visibility,wind_speed_180m,wind_direction_180m,temperature_180m&current=temperature_2m,relative_humidity_2m,wind_speed_10m&forecast_days=7&temperature_unit=celsius&windspeed_unit=kmh&precipitation_unit=mm&timezone=auto";


        var uri = $"v1/forecast?latitude={location.Latitude}&longitude={location.Longitude}" +
                           "&daily=temperature_2m_max,temperature_2m_min,precipitation_sum,weathercode," +
                           "&timezone=auto&forecast_days=7";

logger.LogInformation("Requesting Open-Meteo URL: {BaseAddress}{Uri}", httpClient.BaseAddress, uri);

        var response = await httpClient.GetFromJsonAsync<OpenMeteoResponse>(uri, ct);
        if (response.Daily is null)
        {
            throw new InvalidOperationException("Unable to get weather forecast for the requested location.");
        }
        var forecasts = new List<DailyForecast>();
        for (int i = 0; i < response.Daily.Time.Count; i++)
        {
            forecasts.Add(new DailyForecast(
                DateOnly.Parse(response.Daily.Time[i]),
                response.Daily.TemperatureMax[i],
                response.Daily.TemperatureMin[i],
                response.Daily.PrecipitationSum[i],
                response.Daily.WeatherCode[i],
                WeatherCodeMapper.ToDescription(response.Daily.WeatherCode[i])));


           
                
        }
        var result = new WeatherForecastResult(forecasts);
        return result;
    }


}
