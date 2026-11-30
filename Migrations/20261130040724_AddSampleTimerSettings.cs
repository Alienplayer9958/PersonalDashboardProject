using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PersonalDashboard.Migrations
{
    /// <inheritdoc />
    public partial class AddSampleTimerSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "TIMER_SETTING",
                columns: new[] { "TimerSettingID", "LongBreakMinutes", "ShortBreakMinutes", "WorkDurationMinutes" },
                values: new object[,]
                {
                    { 1, 20, 10, 40 },
                    { 2, 30, 15, 60 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "TIMER_SETTING",
                keyColumn: "TimerSettingID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "TIMER_SETTING",
                keyColumn: "TimerSettingID",
                keyValue: 2);
        }
    }
}
