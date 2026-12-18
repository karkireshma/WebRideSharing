using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Web__ride_sharing.Migrations
{
    /// <inheritdoc />
    public partial class AddRiderIdToTrip : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Reviews_TripId",
                table: "Reviews");

            migrationBuilder.AddColumn<int>(
                name: "RiderId",
                table: "Trips",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_TripId",
                table: "Reviews",
                column: "TripId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Reviews_TripId",
                table: "Reviews");

            migrationBuilder.DropColumn(
                name: "RiderId",
                table: "Trips");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_TripId",
                table: "Reviews",
                column: "TripId");
        }
    }
}
