using TripPlanner.App.Domain.Entites;

namespace TripPlannerApp.Infrastructure.External.Overpass;

public class BuildOverpassQuery
{
    public static  string BuildQuery(double lat, double lon, int radius, IReadOnlyList<PlaceCategory> categories)
{
    var clauses = categories.Select(c =>
    {
        var (key, value) = CategoryMapper.CategoryTagMap[c];
        var tagFilter = value == "*" ? $"[\"{key}\"]" : $"[\"{key}\"=\"{value}\"]";
        return $"node{tagFilter}(around:{radius},{lat},{lon});";
    });

    return $"[out:json][timeout:25];({string.Join("", clauses)});out body;";
}
}