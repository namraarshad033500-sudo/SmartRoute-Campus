using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartRouteCampus.Migrations
{
    /// <inheritdoc />
    public partial class AddDriverIdToBusAlert : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Title",
                table: "BusAlerts");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "BusAlerts");

            migrationBuilder.AlterColumn<string>(
                name: "AlertType",
                table: "BusAlerts",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "DriverId",
                table: "BusAlerts",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_BusAlerts_DriverId",
                table: "BusAlerts",
                column: "DriverId");

            migrationBuilder.AddForeignKey(
                name: "FK_BusAlerts_BusDriver_DriverId",
                table: "BusAlerts",
                column: "DriverId",
                principalTable: "BusDriver",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BusAlerts_BusDriver_DriverId",
                table: "BusAlerts");

            migrationBuilder.DropIndex(
                name: "IX_BusAlerts_DriverId",
                table: "BusAlerts");

            migrationBuilder.DropColumn(
                name: "DriverId",
                table: "BusAlerts");

            migrationBuilder.AlterColumn<string>(
                name: "AlertType",
                table: "BusAlerts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "BusAlerts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "BusAlerts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
