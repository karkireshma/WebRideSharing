using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Web__ride_sharing.Migrations
{
    /// <inheritdoc />
    public partial class AddIsVerifiedToTrip : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsVerified",
                table: "Trips",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "RideOTP",
                table: "Trips",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsVerified",
                table: "Trips");

            migrationBuilder.DropColumn(
                name: "RideOTP",
                table: "Trips");
        }
    }
}
