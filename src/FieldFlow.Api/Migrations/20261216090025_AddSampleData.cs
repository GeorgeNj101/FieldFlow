using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FieldFlow.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddSampleData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Equipment",
                columns: new[] { "Id", "Location", "Model", "Name" },
                values: new object[,]
                {
                    { 1, "Building A, Roof", "RTU-50", "Rooftop Unit 1" },
                    { 2, "Building A, Basement", "BLR-200", "Boiler 1" },
                    { 3, "Building B, Mechanical Room", null, "Chiller 2" }
                });

            migrationBuilder.InsertData(
                table: "Technicians",
                columns: new[] { "Id", "IsActive", "Name", "Trade" },
                values: new object[,]
                {
                    { 1, true, "Ana Reyes", "HVAC" },
                    { 2, true, "Marcus Cole", "Plumbing" },
                    { 3, true, "Priya Shah", "Controls" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Equipment",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Equipment",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Equipment",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Technicians",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Technicians",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Technicians",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
