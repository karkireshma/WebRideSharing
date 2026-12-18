using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Web__ride_sharing.Migrations
{
    /// <inheritdoc />
    public partial class AddUserAndTripFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "vehicleNumber",
                table: "Users",
                newName: "VehicleNumber");

            migrationBuilder.RenameColumn(
                name: "phoneNumber",
                table: "Users",
                newName: "PhoneNumber");

            migrationBuilder.RenameColumn(
                name: "vehicleModal",
                table: "Users",
                newName: "VehicleModel");

            migrationBuilder.RenameColumn(
                name: "paymentMethod",
                table: "Trips",
                newName: "PaymentMethod");

            migrationBuilder.AlterColumn<string>(
                name: "PaymentMethod",
                table: "Trips",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "VehicleNumber",
                table: "Users",
                newName: "vehicleNumber");

            migrationBuilder.RenameColumn(
                name: "PhoneNumber",
                table: "Users",
                newName: "phoneNumber");

            migrationBuilder.RenameColumn(
                name: "VehicleModel",
                table: "Users",
                newName: "vehicleModal");

            migrationBuilder.RenameColumn(
                name: "PaymentMethod",
                table: "Trips",
                newName: "paymentMethod");

            migrationBuilder.AlterColumn<string>(
                name: "paymentMethod",
                table: "Trips",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }
    }
}
