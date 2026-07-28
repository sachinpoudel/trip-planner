namespace TripPlannerApp.Domain.Entites;


public class CostEstimate : IBaseEntity
{
    public decimal FuelCost { get; set; }
    public decimal TollEstimate { get; set; }
    public decimal FoodEstimate { get; set; }
    public decimal AccommodationEstimate { get; set; }
    public decimal MiscellaneousEstimate { get; set; }
    public decimal CostPerPerson { get; set; }
    public decimal TotalTripCost { get; set; }
    public Guid RouteId { get; set; }
    public virtual Route Route { get; set; } = null!;

    public   CostEstimate(decimal fuelCost, decimal totalTripCost, decimal costPerPerson)
    {
        FuelCost = fuelCost;
        TotalTripCost = totalTripCost;
        CostPerPerson = costPerPerson;
    }
}