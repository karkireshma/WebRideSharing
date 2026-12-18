using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Web__ride_sharing.Migrations
{
    /// <inheritdoc />
    public partial class AddNewTrioFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "BookingDate",
                table: "Trips",
                newName: "TripTime");

            migrationBuilder.AddColumn<int>(
                name: "Distance",
                table: "Trips",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "Fare",
                table: "Trips",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "TravelTime",
                table: "Trips",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Distance",
                table: "Trips");

            migrationBuilder.DropColumn(
                name: "Fare",
                table: "Trips");

            migrationBuilder.DropColumn(
                name: "TravelTime",
                table: "Trips");

            migrationBuilder.RenameColumn(
                name: "TripTime",
                table: "Trips",
                newName: "BookingDate");
        }
    }
}
