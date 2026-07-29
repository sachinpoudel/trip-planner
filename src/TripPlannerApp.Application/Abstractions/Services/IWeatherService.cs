using TripPlannerApp.Domain.Entites;

namespace TripPlannerApp.Application.Abstractions.Services;

public record DailyForecast(
    DateOnly Date,
    double MaxTempCelsius,
    double MinTempCelsius,
    double PrecipitationMm,
    int WeatherCode,
    string Description



  
    
);

public record WeatherForecastResult(
    List<DailyForecast> DailyForecasts
);

public interface IWeatherService
{
    Task<WeatherForecastResult> GetForecastAsync(Location location, CancellationToken ct = default);
}
