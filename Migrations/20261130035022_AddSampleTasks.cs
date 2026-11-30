using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PersonalDashboard.Migrations
{
    /// <inheritdoc />
    public partial class AddSampleTasks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "TASK",
                columns: new[] { "TaskID", "Description", "DueDate", "IsCompleted", "Title" },
                values: new object[,]
                {
                    { 1, "Pages 100-124, show work and write cleanly", new DateTime(2026, 11, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Do math homework" },
                    { 2, "Pick up trash, vacuum, dust, and wash clothes", new DateTime(2026, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), false, "Clean room" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "TASK",
                keyColumn: "TaskID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "TASK",
                keyColumn: "TaskID",
                keyValue: 2);
        }
    }
}
