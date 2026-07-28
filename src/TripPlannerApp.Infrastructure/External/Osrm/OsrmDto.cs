using TripPlannerApp.Domain.Entites;

namespace TripPlannerApp.Infrastructure.External.Osrm;


public record OsrmResponse {


    public string Code {get;set;} = string.Empty;
    public List<OsrmRoute> Routes {get;set;} = new List<OsrmRoute>();
}

public class OsrmRoute
{
    public Location Start 
{get;set;} = new Location(0,0);
    public Location End {get;set;} = new Location(0,0);
    public string Polyline {get;set;} = string.Empty;
    public double DistanceKm { get; set; }
    public double Duration { get; set; }
}