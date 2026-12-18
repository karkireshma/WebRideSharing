using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Web__ride_sharing.Migrations
{
    /// <inheritdoc />
    public partial class FixTrioColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Pickup",
                table: "Trips",
                newName: "PickupLocation");

            migrationBuilder.RenameColumn(
                name: "Dropoff",
                table: "Trips",
                newName: "DropoffLocation");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PickupLocation",
                table: "Trips",
                newName: "Pickup");

            migrationBuilder.RenameColumn(
                name: "DropoffLocation",
                table: "Trips",
                newName: "Dropoff");
        }
    }
}
