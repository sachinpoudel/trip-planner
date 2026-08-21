namespace TripPlannerApp.Infrastructure.External.GoogleMap;

public record GooglePlacesResponse(List<GooglePlace>? Places);

public record GooglePlace(
    string Id,
    DisplayName DisplayName,
    string FormattedAddress,
    Location Location,
    double Rating,
    int UserRatingCount,
    string? PrimaryType);

public record DisplayName(string Text, string LanguageCode);
public record Location(double Latitude, double Longitude);

// The clean results your method maps to:
public record PlaceDetailsResult(
    string Id, string Name, string Address, 
    double Lat, double Lng, double Rating, int ReviewsCount);
