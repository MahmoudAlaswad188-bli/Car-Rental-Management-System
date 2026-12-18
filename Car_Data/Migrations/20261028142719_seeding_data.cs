using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Car_Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class seeding_data : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Branches",
                columns: new[] { "ID", "Address", "City", "Email", "Name", "Phone" },
                values: new object[] { 1, "الشارع العام", "حلب", "main@carrental.com", "الفرع الرئيسي", "0999111222" });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "ID", "DOB", "Email", "FirstName", "LastName", "LicenseNumber", "Phone" },
                values: new object[] { 1, new DateTime(2002, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "mahmoud@example.com", "محمود", "الأسود", "SY-998877", "0988776655" });

            migrationBuilder.InsertData(
                table: "VehicleTypes",
                columns: new[] { "ID", "DailyRate", "SeatsCount", "TypeName" },
                values: new object[,]
                {
                    { 1, 50.00m, 5, "SUV" },
                    { 2, 40.00m, 4, "BMW" }
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "ID", "BranchId", "DOB", "Email", "FirstName", "HiredDate", "LastName", "Title" },
                values: new object[] { 1, 1, new DateTime(1995, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "ahmad@carrental.com", "أحمد", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "العلي", "مدير تأجير" });

            migrationBuilder.InsertData(
                table: "Vehicles",
                columns: new[] { "ID", "BranchId", "ManufactureYear", "Model", "PlateNumber", "Status", "VehicleTypeId" },
                values: new object[,]
                {
                    { 1, 1, 2024, "Lexus NX", "ALE-1020", "Rented", 1 },
                    { 2, 1, 2020, "BMW M5", "MME-19658", "Available", 2 }
                });

            migrationBuilder.InsertData(
                table: "Rentals",
                columns: new[] { "ID", "CustomerId", "EndDate", "StartDate", "TotalPrice", "VehicleId" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 10, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 150m, 1 },
                    { 2, 1, new DateTime(2026, 11, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 200m, 2 }
                });

            migrationBuilder.InsertData(
                table: "Payments",
                columns: new[] { "ID", "Amount", "CreatedDate", "RentalId" },
                values: new object[,]
                {
                    { 1, 150.00m, new DateTime(2026, 10, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 2, 200.00m, new DateTime(2026, 10, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 2 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "ID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Rentals",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Rentals",
                keyColumn: "ID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "ID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Branches",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "VehicleTypes",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "VehicleTypes",
                keyColumn: "ID",
                keyValue: 2);
        }
    }
}
