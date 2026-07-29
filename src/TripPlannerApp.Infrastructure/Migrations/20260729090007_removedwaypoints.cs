using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TripPlannerApp.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class removedwaypoints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Waypoints",
                table: "Routes");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Waypoints",
                table: "Routes",
                type: "text",
                nullable: false,
                defaultValue: "");
        }
    }
}
