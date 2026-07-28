using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TripPlannerApp.Domain.Entites;

namespace TripPlannerApp.Infrastructure.Persistence.Configurations;

public class RouteConfiguration : IEntityTypeConfiguration<Route>
{
    public void Configure(EntityTypeBuilder<Route> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.DistanceKm).IsRequired();
        builder.Property(x => x.DurationTime).IsRequired();
        builder.Property(x => x.Pollyline).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.UpdatedAt).IsRequired();

        builder.OwnsOne(r => r.Origin, sl =>
        {
            sl.Property(l => l.Latitude).HasColumnName("StartLatitude").IsRequired();
            sl.Property(l => l.Longitude).HasColumnName("StartLongitude").IsRequired();
            sl.Property(l => l.Name).HasColumnName("StartLocationName").IsRequired();
        });

        builder.OwnsOne(r => r.Destination, el =>
        {
            el.Property(l => l.Latitude).HasColumnName("EndLatitude").IsRequired();
            el.Property(l => l.Longitude).HasColumnName("EndLongitude").IsRequired();
            el.Property(l => l.Name).HasColumnName("EndLocationName").IsRequired();
        });

        builder.Navigation(r => r.Origin).IsRequired();
        builder.Navigation(r => r.Destination).IsRequired();

        builder.HasOne(x => x.Transportation)
            .WithMany()
            .HasForeignKey(x => x.TransportationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.CostEstimate)
            .WithOne(x => x.Route)
            .HasForeignKey(x => x.RouteId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
