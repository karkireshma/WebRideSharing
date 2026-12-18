using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Web__ride_sharing.Migrations
{
    /// <inheritdoc />
    public partial class AddNew : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "phoneNumber",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "vehicleModal",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "vehicleNumber",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RiderId",
                table: "Trips",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "paymentMethod",
                table: "Trips",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Trips_RiderId",
                table: "Trips",
                column: "RiderId");

            migrationBuilder.AddForeignKey(
                name: "FK_Trips_Users_RiderId",
                table: "Trips",
                column: "RiderId",
                principalTable: "Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Trips_Users_RiderId",
                table: "Trips");

            migrationBuilder.DropIndex(
                name: "IX_Trips_RiderId",
                table: "Trips");

            migrationBuilder.DropColumn(
                name: "phoneNumber",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "vehicleModal",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "vehicleNumber",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "RiderId",
                table: "Trips");

            migrationBuilder.DropColumn(
                name: "paymentMethod",
                table: "Trips");
        }
    }
}
