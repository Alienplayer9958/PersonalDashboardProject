using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PersonalDashboard.Migrations
{
    /// <inheritdoc />
    public partial class AddSampleRelationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "EVENT_SHORTCUT",
                columns: new[] { "EventID", "ShortcutID" },
                values: new object[] { 2, 1 });

            migrationBuilder.InsertData(
                table: "TASK_SHORTCUT",
                columns: new[] { "ShortcutID", "TaskID" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 2, 2 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "EVENT_SHORTCUT",
                keyColumns: new[] { "EventID", "ShortcutID" },
                keyValues: new object[] { 2, 1 });

            migrationBuilder.DeleteData(
                table: "TASK_SHORTCUT",
                keyColumns: new[] { "ShortcutID", "TaskID" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "TASK_SHORTCUT",
                keyColumns: new[] { "ShortcutID", "TaskID" },
                keyValues: new object[] { 2, 2 });
        }
    }
}
