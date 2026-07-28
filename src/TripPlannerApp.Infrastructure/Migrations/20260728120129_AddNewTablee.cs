using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TripPlannerApp.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddNewTablee : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Transportations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    VehicleType = table.Column<int>(type: "integer", nullable: false),
                    FuelConsumptionPer100Km = table.Column<double>(type: "double precision", nullable: false),
                    SeatingCapacity = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transportations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Routes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    StartLatitude = table.Column<double>(type: "double precision", nullable: false),
                    StartLongitude = table.Column<double>(type: "double precision", nullable: false),
                    StartLocationName = table.Column<string>(type: "text", nullable: false),
                    EndLatitude = table.Column<double>(type: "double precision", nullable: false),
                    EndLongitude = table.Column<double>(type: "double precision", nullable: false),
                    EndLocationName = table.Column<string>(type: "text", nullable: false),
                    DistanceKm = table.Column<double>(type: "double precision", nullable: false),
                    DurationTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Pollyline = table.Column<string>(type: "text", nullable: false),
                    TransportationId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Routes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Routes_Transportations_TransportationId",
                        column: x => x.TransportationId,
                        principalTable: "Transportations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CostEstimates",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FuelCost = table.Column<decimal>(type: "numeric", nullable: false),
                    TollEstimate = table.Column<decimal>(type: "numeric", nullable: false),
                    FoodEstimate = table.Column<decimal>(type: "numeric", nullable: false),
                    AccommodationEstimate = table.Column<decimal>(type: "numeric", nullable: false),
                    MiscellaneousEstimate = table.Column<decimal>(type: "numeric", nullable: false),
                    CostPerPerson = table.Column<decimal>(type: "numeric", nullable: false),
                    TotalTripCost = table.Column<decimal>(type: "numeric", nullable: false),
                    RouteId = table.Column<Guid>(type: "uuid", nullable: false),
                    RouteId1 = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CostEstimates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CostEstimates_Routes_RouteId",
                        column: x => x.RouteId,
                        principalTable: "Routes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CostEstimates_Routes_RouteId1",
                        column: x => x.RouteId1,
                        principalTable: "Routes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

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
                name: "IX_CostEstimates_RouteId",
                table: "CostEstimates",
                column: "RouteId");

            migrationBuilder.CreateIndex(
                name: "IX_CostEstimates_RouteId1",
                table: "CostEstimates",
                column: "RouteId1");

            migrationBuilder.CreateIndex(
                name: "IX_Routes_TransportationId",
                table: "Routes",
                column: "TransportationId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CostEstimates");

            migrationBuilder.DropTable(
                name: "Routes");

            migrationBuilder.DropTable(
                name: "Transportations");
        }
    }
}
