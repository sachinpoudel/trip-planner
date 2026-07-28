using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TripPlannerApp.Domain.Entites;

namespace TripPlannerApp.Infrastructure.Persistence.Configurations;


public class CostEstimateConfiguration : IEntityTypeConfiguration<CostEstimate>
{
    public void Configure(EntityTypeBuilder<CostEstimate> builder)
    {
       builder.HasKey(x => x.Id);
       builder.Property(x => x.FuelCost);
       builder.Property(x => x.TollEstimate);
       builder.Property(x => x.FoodEstimate);
       builder.Property(x => x.AccommodationEstimate);
       builder.Property(x => x.MiscellaneousEstimate);
       builder.Property(x => x.CostPerPerson);
       builder.Property(x => x.TotalTripCost);

       builder.HasOne(x => x.Route)
           .WithMany(x => x.CostEstimate)
           .HasForeignKey(x => x.RouteId)
           .OnDelete(DeleteBehavior.Cascade);
        }
}