using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FieldFlow.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddCsvSampleData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Equipment",
                columns: new[] { "Id", "Location", "Model", "Name" },
                values: new object[,]
                {
                    { 4, "Building C, Roof", null, "RTU-1" },
                    { 5, "Building C, Basement", null, "Boiler-2" },
                    { 6, "Building C, Lobby", null, "TSTAT-9" },
                    { 7, "Building C, Mechanical Room", null, "AHU-3" },
                    { 8, "Building C, Controls Panel", null, "CTRL-7" }
                });

            migrationBuilder.InsertData(
                table: "Technicians",
                columns: new[] { "Id", "IsActive", "Name", "Trade" },
                values: new object[,]
                {
                    { 4, true, "Maria Lopez", "HVAC" },
                    { 5, true, "James Carter", "HVAC" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Equipment",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Equipment",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Equipment",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Equipment",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Equipment",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Technicians",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Technicians",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}
