using TripPlannerApp.Application.Abstractions.Services;
using TripPlannerApp.Domain.Entites;

namespace TripPlannerApp.Application.Common;

public class CostEstimationService {

public CostEstimate CalculateCost(double distanceKm, Transportation vehicle, int peopleCount, decimal fuelPricePerLitre)
{
    var fuelNeeded = distanceKm / 100.0 * vehicle.FuelConsumptionPer100Km;
    var fuelCost = (decimal)fuelNeeded * fuelPricePerLitre;
    var costPerPerson = peopleCount > 0 ? fuelCost / peopleCount : fuelCost;
    var totalCost = fuelCost; 

    return new CostEstimate(fuelCost, totalCost, costPerPerson);
}
}   