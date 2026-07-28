using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TripPlannerApp.Domain.Entites;
using TripPlannerApp.Domain.Enums;

namespace TripPlannerApp.Infrastructure.Persistence.Configurations;


public class TransportationConfiguration : IEntityTypeConfiguration<Transportation>
{
    public void Configure(EntityTypeBuilder<Transportation> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.VehicleType).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.UpdatedAt).IsRequired();

        builder.HasMany(x => x.Routes)
            .WithOne(x => x.Transportation)
            .HasForeignKey(x => x.TransportationId)
            .OnDelete(DeleteBehavior.Cascade);

            builder.HasData(
                  new
    {
        Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
        VehicleType = VehicleType.PRIVATE_CAR,
        // FuelType = FuelType.PETROL,
        FuelConsumptionPer100Km = 8.0,
        SeatingCapacity = 5,
        CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
        UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
    },
    new
    {
        Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
        VehicleType = VehicleType.BUS,
        // FuelType = FuelType.DIESEL,
        FuelConsumptionPer100Km = 12.0,
        SeatingCapacity = 40,
        CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
        UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
    },
    new
    {
        Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
        VehicleType = VehicleType.MOTORBIKE,
        // FuelType = FuelType.PETROL,
        FuelConsumptionPer100Km = 5.0,
        SeatingCapacity = 2,
        CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
        UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
    },
    new
    {
        Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
        VehicleType = VehicleType.TOURIST_BUS,
        // FuelType = FuelType.DIESEL,
        FuelConsumptionPer100Km = 15.0,
        SeatingCapacity = 45,
        CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
        UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
    },
    new
    {
        Id = Guid.Parse("55555555-5555-5555-5555-555555555555"),
        VehicleType = VehicleType.MICROBUS,
        // FuelType = FuelType.DIESEL,
        FuelConsumptionPer100Km = 10.0,
        SeatingCapacity = 12,
        CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
        UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
    },
    new
    {
        Id = Guid.Parse("66666666-6666-6666-6666-666666666666"),
        VehicleType = VehicleType.JEEP,
        // FuelType = FuelType.DIESEL,
        FuelConsumptionPer100Km = 10.0,
        SeatingCapacity = 7,
        CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
        UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
    }
);
    }
}