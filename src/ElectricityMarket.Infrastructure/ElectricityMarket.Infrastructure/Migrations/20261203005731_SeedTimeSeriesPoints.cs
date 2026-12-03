using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ElectricityMarket.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedTimeSeriesPoints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "TimeSeriesPoints",
                columns: new[] { "Id", "EndTimeUtc", "StartTimeUtc", "TimeSeriesId", "Value" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 3, 11, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 3, 10, 0, 0, 0, DateTimeKind.Utc), new Guid("10000000-0000-0000-0000-000000000001"), 102.5m },
                    { 2, new DateTime(2026, 12, 3, 11, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 3, 10, 0, 0, 0, DateTimeKind.Utc), new Guid("10000000-0000-0000-0000-000000000002"), 105.0m },
                    { 3, new DateTime(2026, 12, 3, 11, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 3, 10, 0, 0, 0, DateTimeKind.Utc), new Guid("10000000-0000-0000-0000-000000000003"), 107.5m },
                    { 4, new DateTime(2026, 12, 3, 11, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 3, 10, 0, 0, 0, DateTimeKind.Utc), new Guid("10000000-0000-0000-0000-000000000004"), 110.0m },
                    { 5, new DateTime(2026, 12, 3, 11, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 3, 10, 0, 0, 0, DateTimeKind.Utc), new Guid("10000000-0000-0000-0000-000000000005"), 112.5m },
                    { 6, new DateTime(2026, 12, 3, 11, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 3, 10, 0, 0, 0, DateTimeKind.Utc), new Guid("10000000-0000-0000-0000-000000000006"), 115.0m },
                    { 7, new DateTime(2026, 12, 3, 11, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 3, 10, 0, 0, 0, DateTimeKind.Utc), new Guid("10000000-0000-0000-0000-000000000007"), 117.5m },
                    { 8, new DateTime(2026, 12, 3, 11, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 3, 10, 0, 0, 0, DateTimeKind.Utc), new Guid("10000000-0000-0000-0000-000000000008"), 120.0m },
                    { 9, new DateTime(2026, 12, 3, 11, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 3, 10, 0, 0, 0, DateTimeKind.Utc), new Guid("10000000-0000-0000-0000-000000000009"), 122.5m },
                    { 10, new DateTime(2026, 12, 3, 11, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 3, 10, 0, 0, 0, DateTimeKind.Utc), new Guid("10000000-0000-0000-0000-000000000010"), 125.0m },
                    { 11, new DateTime(2026, 12, 3, 11, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 3, 10, 0, 0, 0, DateTimeKind.Utc), new Guid("10000000-0000-0000-0000-000000000011"), 127.5m },
                    { 12, new DateTime(2026, 12, 3, 11, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 3, 10, 0, 0, 0, DateTimeKind.Utc), new Guid("10000000-0000-0000-0000-000000000012"), 130.0m },
                    { 13, new DateTime(2026, 12, 3, 11, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 3, 10, 0, 0, 0, DateTimeKind.Utc), new Guid("10000000-0000-0000-0000-000000000013"), 132.5m },
                    { 14, new DateTime(2026, 12, 3, 11, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 3, 10, 0, 0, 0, DateTimeKind.Utc), new Guid("10000000-0000-0000-0000-000000000014"), 135.0m },
                    { 15, new DateTime(2026, 12, 3, 11, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 3, 10, 0, 0, 0, DateTimeKind.Utc), new Guid("10000000-0000-0000-0000-000000000015"), 137.5m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "TimeSeriesPoints",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "TimeSeriesPoints",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "TimeSeriesPoints",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "TimeSeriesPoints",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "TimeSeriesPoints",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "TimeSeriesPoints",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "TimeSeriesPoints",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "TimeSeriesPoints",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "TimeSeriesPoints",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "TimeSeriesPoints",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "TimeSeriesPoints",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "TimeSeriesPoints",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "TimeSeriesPoints",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "TimeSeriesPoints",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "TimeSeriesPoints",
                keyColumn: "Id",
                keyValue: 15);
        }
    }
}
