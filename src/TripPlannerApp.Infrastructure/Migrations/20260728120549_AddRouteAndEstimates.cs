using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TripPlannerApp.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddRouteAndEstimates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CostEstimates_Routes_RouteId1",
                table: "CostEstimates");

            migrationBuilder.DropIndex(
                name: "IX_CostEstimates_RouteId1",
                table: "CostEstimates");

            migrationBuilder.DeleteData(
                table: "Transportations",
                keyColumn: "Id",
                keyValue: new Guid("09e06686-ab63-428e-8e89-c5faca7f6e1d"));

            migrationBuilder.DeleteData(
                table: "Transportations",
                keyColumn: "Id",
                keyValue: new Guid("81d51422-ac7d-469b-b4bc-87bc45fc31fa"));

            migrationBuilder.DeleteData(
                table: "Transportations",
                keyColumn: "Id",
                keyValue: new Guid("b2b5a8e8-0162-4393-a776-574d56357668"));

            migrationBuilder.DeleteData(
                table: "Transportations",
                keyColumn: "Id",
                keyValue: new Guid("bd8e0214-2eff-4c1a-a4a9-f027711d130d"));

            migrationBuilder.DeleteData(
                table: "Transportations",
                keyColumn: "Id",
                keyValue: new Guid("eb97f92d-cdc6-4cc8-9cbb-55dfdcf07900"));

            migrationBuilder.DeleteData(
                table: "Transportations",
                keyColumn: "Id",
                keyValue: new Guid("fc9ece06-3f6c-4ff6-8c8b-1aaf0b7cb47c"));

            migrationBuilder.DropColumn(
                name: "RouteId1",
                table: "CostEstimates");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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

            migrationBuilder.AddColumn<Guid>(
                name: "RouteId1",
                table: "CostEstimates",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.InsertData(
                table: "Transportations",
                columns: new[] { "Id", "CreatedAt", "FuelConsumptionPer100Km", "SeatingCapacity", "UpdatedAt", "VehicleType" },
                values: new object[,]
                {
                    { new Guid("09e06686-ab63-428e-8e89-c5faca7f6e1d"), new DateTime(2026, 7, 28, 12, 1, 28, 41, DateTimeKind.Utc).AddTicks(5833), 12.0, 40, new DateTime(2026, 7, 28, 12, 1, 28, 41, DateTimeKind.Utc).AddTicks(5834), 0 },
                    { new Guid("81d51422-ac7d-469b-b4bc-87bc45fc31fa"), new DateTime(2026, 7, 28, 12, 1, 28, 41, DateTimeKind.Utc).AddTicks(5847), 5.0, 2, new DateTime(2026, 7, 28, 12, 1, 28, 41, DateTimeKind.Utc).AddTicks(5848), 6 },
                    { new Guid("b2b5a8e8-0162-4393-a776-574d56357668"), new DateTime(2026, 7, 28, 12, 1, 28, 41, DateTimeKind.Utc).AddTicks(5860), 15.0, 45, new DateTime(2026, 7, 28, 12, 1, 28, 41, DateTimeKind.Utc).AddTicks(5860), 1 },
                    { new Guid("bd8e0214-2eff-4c1a-a4a9-f027711d130d"), new DateTime(2026, 7, 28, 12, 1, 28, 41, DateTimeKind.Utc).AddTicks(5872), 10.0, 12, new DateTime(2026, 7, 28, 12, 1, 28, 41, DateTimeKind.Utc).AddTicks(5873), 2 },
                    { new Guid("eb97f92d-cdc6-4cc8-9cbb-55dfdcf07900"), new DateTime(2026, 7, 28, 12, 1, 28, 41, DateTimeKind.Utc).AddTicks(4333), 8.0, 5, new DateTime(2026, 7, 28, 12, 1, 28, 41, DateTimeKind.Utc).AddTicks(4333), 5 },
                    { new Guid("fc9ece06-3f6c-4ff6-8c8b-1aaf0b7cb47c"), new DateTime(2026, 7, 28, 12, 1, 28, 41, DateTimeKind.Utc).AddTicks(5885), 10.0, 7, new DateTime(2026, 7, 28, 12, 1, 28, 41, DateTimeKind.Utc).AddTicks(5885), 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CostEstimates_RouteId1",
                table: "CostEstimates",
                column: "RouteId1");

            migrationBuilder.AddForeignKey(
                name: "FK_CostEstimates_Routes_RouteId1",
                table: "CostEstimates",
                column: "RouteId1",
                principalTable: "Routes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
