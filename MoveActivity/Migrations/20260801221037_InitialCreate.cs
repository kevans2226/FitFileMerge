using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MoveActivity.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Records",
                columns: table => new
                {
                    FileName = table.Column<string>(type: "TEXT", nullable: false),
                    LocalTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                    StartTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                    TotalTimerTime = table.Column<float>(type: "REAL", nullable: true),
                    Sport = table.Column<byte>(type: "INTEGER", nullable: true),
                    SubSport = table.Column<byte>(type: "INTEGER", nullable: true),
                    ManufactureId = table.Column<ushort>(type: "INTEGER", nullable: true),
                    TotalDistance = table.Column<float>(type: "REAL", nullable: true),
                    AvgHeartRate = table.Column<byte>(type: "INTEGER", nullable: true),
                    Calories = table.Column<float>(type: "REAL", nullable: true),
                    TotalAscent = table.Column<float>(type: "REAL", nullable: true),
                    AvgSpeed = table.Column<float>(type: "REAL", nullable: true),
                    PositionLat = table.Column<int>(type: "INTEGER", nullable: true),
                    PositionLon = table.Column<int>(type: "INTEGER", nullable: true),
                    SportName = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Records", x => x.FileName);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Records");
        }
    }
}
