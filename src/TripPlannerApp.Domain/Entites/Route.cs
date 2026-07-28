namespace TripPlannerApp.Domain.Entites;



public class Route : IBaseEntity
{
    
    public Location Origin { get; set; } 
    public Location Destination {get;set;} 
    public double DistanceKm {get;set;}
    public DateTime DurationTime {get;set;}
    public string Pollyline {get;set;} = string.Empty;

    public virtual Transportation Transportation {get;set;} = null!;
    public Guid TransportationId {get;set;}
    public ICollection<CostEstimate> CostEstimate {get;set;} = new List<CostEstimate>();



    private Route() { }

    public Route(Location start , Location end, double distanceKm, DateTime durationTime, string pollyline)
    {
        Origin = start;
        Destination = end;
        DistanceKm = distanceKm;
        DurationTime = durationTime;
        Pollyline = pollyline;
     
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }
}