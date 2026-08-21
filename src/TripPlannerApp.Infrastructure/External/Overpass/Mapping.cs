
using TripPlanner.App.Domain.Entites;

namespace TripPlannerApp.Infrastructure.External.Overpass;

public class CategoryMapper {

public static readonly Dictionary<PlaceCategory, (string key, string value)> CategoryTagMap = new()
{
    [PlaceCategory.Hotel] = ("tourism", "hotel"),
    [PlaceCategory.Restaurant] = ("amenity", "restaurant"),
    [PlaceCategory.Attraction] = ("tourism", "attraction"),
    // [PlaceCategory.HistoricSite] = ("historic", "*"),   // wildcard: any historic tag
    [PlaceCategory.NaturalFeature] = ("natural", "*"),
    [PlaceCategory.ReligiousSite] = ("amenity", "place_of_worship")
};
}