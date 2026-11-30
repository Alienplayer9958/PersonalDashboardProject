using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PersonalDashboard.Migrations
{
    /// <inheritdoc />
    public partial class AddSampleCalendarEvents : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "CALENDAR_EVENT",
                columns: new[] { "EventID", "Description", "EndDateTime", "StartDateTime", "TaskID", "Title" },
                values: new object[,]
                {
                    { 1, "Pages 100-124, show work and write cleanly", new DateTime(2026, 11, 21, 23, 59, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Do math homework" },
                    { 2, "Test is on last weeks homework and unit", new DateTime(2026, 11, 25, 15, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 25, 13, 0, 0, 0, DateTimeKind.Unspecified), null, "Math Test" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "CALENDAR_EVENT",
                keyColumn: "EventID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "CALENDAR_EVENT",
                keyColumn: "EventID",
                keyValue: 2);
        }
    }
}
