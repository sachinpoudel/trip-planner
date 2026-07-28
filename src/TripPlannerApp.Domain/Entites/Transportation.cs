using TripPlannerApp.Domain.Enums;

namespace TripPlannerApp.Domain.Entites;


public class Transportation : IBaseEntity
{
    public VehicleType VehicleType { get; private set; }
    // public FuelType FuelType { get; private set; }
    public double FuelConsumptionPer100Km { get; private set; }   
    public int SeatingCapacity { get; private set; }

    public ICollection<Route> Routes { get; set; } = new List<Route>();

    private Transportation() { } // EF Core

    public Transportation(VehicleType vehicleType,  double fuelConsumptionPer100Km, int seatingCapacity)
    {
        VehicleType = vehicleType;
        FuelConsumptionPer100Km = fuelConsumptionPer100Km;
        SeatingCapacity = seatingCapacity;
    }
}