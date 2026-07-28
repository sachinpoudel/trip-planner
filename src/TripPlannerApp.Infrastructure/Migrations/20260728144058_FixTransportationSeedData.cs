using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TripPlannerApp.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixTransportationSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Transportations",
                keyColumn: "Id",
                keyValue: new Guid("71bcc464-2f46-4c0f-b519-76b9a6ce0a0d"));

            migrationBuilder.DeleteData(
                table: "Transportations",
                keyColumn: "Id",
                keyValue: new Guid("78d91a29-783f-4c46-8220-b079e47375a6"));

            migrationBuilder.DeleteData(
                table: "Transportations",
                keyColumn: "Id",
                keyValue: new Guid("98f32f8e-6d09-412b-b12b-4b1564814cf5"));

            migrationBuilder.DeleteData(
                table: "Transportations",
                keyColumn: "Id",
                keyValue: new Guid("d61de7aa-836b-4ac5-94da-7a07897e8917"));

            migrationBuilder.DeleteData(
                table: "Transportations",
                keyColumn: "Id",
                keyValue: new Guid("d71be431-a20c-4424-b482-58d909192397"));

            migrationBuilder.DeleteData(
                table: "Transportations",
                keyColumn: "Id",
                keyValue: new Guid("df005f9e-8e2b-432d-9cea-95bb803d18c0"));

            migrationBuilder.InsertData(
                table: "Transportations",
                columns: new[] { "Id", "CreatedAt", "FuelConsumptionPer100Km", "SeatingCapacity", "UpdatedAt", "VehicleType" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 8.0, 5, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 5 },
                    { new Guid("22222222-2222-2222-2222-222222222222"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 12.0, 40, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { new Guid("33333333-3333-3333-3333-333333333333"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 5.0, 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 6 },
                    { new Guid("44444444-4444-4444-4444-444444444444"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 15.0, 45, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { new Guid("55555555-5555-5555-5555-555555555555"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 10.0, 12, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2 },
                    { new Guid("66666666-6666-6666-6666-666666666666"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 10.0, 7, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Transportations",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"));

            migrationBuilder.DeleteData(
                table: "Transportations",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"));

            migrationBuilder.DeleteData(
                table: "Transportations",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"));

            migrationBuilder.DeleteData(
                table: "Transportations",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"));

            migrationBuilder.DeleteData(
                table: "Transportations",
                keyColumn: "Id",
                keyValue: new Guid("55555555-5555-5555-5555-555555555555"));

            migrationBuilder.DeleteData(
                table: "Transportations",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666666"));

            migrationBuilder.InsertData(
                table: "Transportations",
                columns: new[] { "Id", "CreatedAt", "FuelConsumptionPer100Km", "SeatingCapacity", "UpdatedAt", "VehicleType" },
                values: new object[,]
                {
                    { new Guid("71bcc464-2f46-4c0f-b519-76b9a6ce0a0d"), new DateTime(2026, 7, 28, 12, 5, 48, 70, DateTimeKind.Utc).AddTicks(8586), 10.0, 7, new DateTime(2026, 7, 28, 12, 5, 48, 70, DateTimeKind.Utc).AddTicks(8587), 3 },
                    { new Guid("78d91a29-783f-4c46-8220-b079e47375a6"), new DateTime(2026, 7, 28, 12, 5, 48, 70, DateTimeKind.Utc).AddTicks(8554), 15.0, 45, new DateTime(2026, 7, 28, 12, 5, 48, 70, DateTimeKind.Utc).AddTicks(8554), 1 },
                    { new Guid("98f32f8e-6d09-412b-b12b-4b1564814cf5"), new DateTime(2026, 7, 28, 12, 5, 48, 70, DateTimeKind.Utc).AddTicks(8539), 5.0, 2, new DateTime(2026, 7, 28, 12, 5, 48, 70, DateTimeKind.Utc).AddTicks(8539), 6 },
                    { new Guid("d61de7aa-836b-4ac5-94da-7a07897e8917"), new DateTime(2026, 7, 28, 12, 5, 48, 70, DateTimeKind.Utc).AddTicks(6436), 8.0, 5, new DateTime(2026, 7, 28, 12, 5, 48, 70, DateTimeKind.Utc).AddTicks(6437), 5 },
                    { new Guid("d71be431-a20c-4424-b482-58d909192397"), new DateTime(2026, 7, 28, 12, 5, 48, 70, DateTimeKind.Utc).AddTicks(8570), 10.0, 12, new DateTime(2026, 7, 28, 12, 5, 48, 70, DateTimeKind.Utc).AddTicks(8571), 2 },
                    { new Guid("df005f9e-8e2b-432d-9cea-95bb803d18c0"), new DateTime(2026, 7, 28, 12, 5, 48, 70, DateTimeKind.Utc).AddTicks(8518), 12.0, 40, new DateTime(2026, 7, 28, 12, 5, 48, 70, DateTimeKind.Utc).AddTicks(8518), 0 }
                });
        }
    }
}
