using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartRouteCampus.Migrations
{
    /// <inheritdoc />
    public partial class AddAlertColumnsToDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BusId",
                table: "BusAlerts");

            migrationBuilder.AddColumn<string>(
                name: "AlertType",
                table: "BusAlerts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "BusAlerts",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "BusAlerts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AlertType",
                table: "BusAlerts");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "BusAlerts");

            migrationBuilder.DropColumn(
                name: "Title",
                table: "BusAlerts");

            migrationBuilder.AddColumn<int>(
                name: "BusId",
                table: "BusAlerts",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
