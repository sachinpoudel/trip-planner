namespace TripPlannerApp.Domain.Entites;

public class Weather : IBaseEntity{
   double TemperatureCelsius { get; set; }
    string Description { get; set; } = string.Empty;

    string Condition { get; set; } = string.Empty;

    double Humidity { get; set; }
    double WindSpeed { get; set; }


    private Weather() { } // EF Core


    public Weather(double temperatureCelsius, string description, string condition, double humidity, double windSpeed)
    {
        TemperatureCelsius = temperatureCelsius;
        Description = description;
        Condition = condition;
        Humidity = humidity;
        WindSpeed = windSpeed;
    }
    
}