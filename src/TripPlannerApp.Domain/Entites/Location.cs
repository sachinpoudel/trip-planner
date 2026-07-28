using TripPlannerApp.Domain.Common;

namespace TripPlannerApp.Domain.Entites;

public class Location : ValueObject
{
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string? Name { get; set; }


    private Location() { }
    public Location(double latitude, double longitude, string? name = null)
    {
        if (latitude is < -90 or > 90)
            throw new ArgumentException("Invalid latitude", nameof(latitude));
        if (longitude is < -180 or > 180)
            throw new ArgumentException("Invalid longitude", nameof(longitude));

        Latitude = latitude;
        Longitude = longitude;
        Name = name;
    }
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Latitude;
        yield return Longitude;
    }
}
