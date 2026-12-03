using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ElectricityMarket.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BidingZones",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BidingZones", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TimeSeries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    Type = table.Column<int>(type: "int", nullable: false),
                    BiddingZoneId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DestinationBiddingZoneId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Unit = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TimeSeries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TimeSeries_BidingZones_BiddingZoneId",
                        column: x => x.BiddingZoneId,
                        principalTable: "BidingZones",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TimeSeries_BidingZones_DestinationBiddingZoneId",
                        column: x => x.DestinationBiddingZoneId,
                        principalTable: "BidingZones",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TimeSeriesPoints",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TimeSeriesId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StartTimeUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndTimeUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Value = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TimeSeriesPoints", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TimeSeriesPoints_TimeSeries_TimeSeriesId",
                        column: x => x.TimeSeriesId,
                        principalTable: "TimeSeries",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "BidingZones",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000001"), "DK1" },
                    { new Guid("00000000-0000-0000-0000-000000000002"), "DK2" },
                    { new Guid("00000000-0000-0000-0000-000000000003"), "DK3" },
                    { new Guid("00000000-0000-0000-0000-000000000004"), "SE1" },
                    { new Guid("00000000-0000-0000-0000-000000000005"), "SE2" },
                    { new Guid("00000000-0000-0000-0000-000000000006"), "No1" }
                });

            migrationBuilder.InsertData(
                table: "TimeSeries",
                columns: new[] { "Id", "BiddingZoneId", "DestinationBiddingZoneId", "Type", "Unit" },
                values: new object[,]
                {
                    { new Guid("10000000-0000-0000-0000-000000000001"), new Guid("00000000-0000-0000-0000-000000000001"), new Guid("00000000-0000-0000-0000-000000000005"), 0, "MW" },
                    { new Guid("10000000-0000-0000-0000-000000000002"), new Guid("00000000-0000-0000-0000-000000000001"), new Guid("00000000-0000-0000-0000-000000000003"), 1, "MW" },
                    { new Guid("10000000-0000-0000-0000-000000000003"), new Guid("00000000-0000-0000-0000-000000000002"), new Guid("00000000-0000-0000-0000-000000000006"), 0, "MW" },
                    { new Guid("10000000-0000-0000-0000-000000000004"), new Guid("00000000-0000-0000-0000-000000000002"), new Guid("00000000-0000-0000-0000-000000000004"), 1, "MW" },
                    { new Guid("10000000-0000-0000-0000-000000000005"), new Guid("00000000-0000-0000-0000-000000000003"), new Guid("00000000-0000-0000-0000-000000000002"), 0, "MW" },
                    { new Guid("10000000-0000-0000-0000-000000000006"), new Guid("00000000-0000-0000-0000-000000000003"), new Guid("00000000-0000-0000-0000-000000000005"), 1, "MW" },
                    { new Guid("10000000-0000-0000-0000-000000000007"), new Guid("00000000-0000-0000-0000-000000000004"), new Guid("00000000-0000-0000-0000-000000000001"), 0, "MW" },
                    { new Guid("10000000-0000-0000-0000-000000000008"), new Guid("00000000-0000-0000-0000-000000000004"), new Guid("00000000-0000-0000-0000-000000000003"), 1, "MW" },
                    { new Guid("10000000-0000-0000-0000-000000000009"), new Guid("00000000-0000-0000-0000-000000000005"), new Guid("00000000-0000-0000-0000-000000000006"), 0, "MW" },
                    { new Guid("10000000-0000-0000-0000-000000000010"), new Guid("00000000-0000-0000-0000-000000000005"), new Guid("00000000-0000-0000-0000-000000000002"), 1, "MW" },
                    { new Guid("10000000-0000-0000-0000-000000000011"), new Guid("00000000-0000-0000-0000-000000000006"), new Guid("00000000-0000-0000-0000-000000000004"), 0, "MW" },
                    { new Guid("10000000-0000-0000-0000-000000000012"), new Guid("00000000-0000-0000-0000-000000000006"), new Guid("00000000-0000-0000-0000-000000000001"), 1, "MW" },
                    { new Guid("10000000-0000-0000-0000-000000000013"), new Guid("00000000-0000-0000-0000-000000000001"), new Guid("00000000-0000-0000-0000-000000000006"), 0, "MWh" },
                    { new Guid("10000000-0000-0000-0000-000000000014"), new Guid("00000000-0000-0000-0000-000000000003"), new Guid("00000000-0000-0000-0000-000000000001"), 1, "MWh" },
                    { new Guid("10000000-0000-0000-0000-000000000015"), new Guid("00000000-0000-0000-0000-000000000005"), new Guid("00000000-0000-0000-0000-000000000004"), 0, "MWh" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_TimeSeries_BiddingZoneId",
                table: "TimeSeries",
                column: "BiddingZoneId");

            migrationBuilder.CreateIndex(
                name: "IX_TimeSeries_DestinationBiddingZoneId",
                table: "TimeSeries",
                column: "DestinationBiddingZoneId");

            migrationBuilder.CreateIndex(
                name: "IX_TimeSeriesPoints_TimeSeriesId",
                table: "TimeSeriesPoints",
                column: "TimeSeriesId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TimeSeriesPoints");

            migrationBuilder.DropTable(
                name: "TimeSeries");

            migrationBuilder.DropTable(
                name: "BidingZones");
        }
    }
}
