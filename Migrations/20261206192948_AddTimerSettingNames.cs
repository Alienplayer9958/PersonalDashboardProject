using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PersonalDashboard.Migrations
{
    /// <inheritdoc />
    public partial class AddTimerSettingNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsPreset",
                table: "TIMER_SETTING",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "TIMER_SETTING",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "TIMER_SETTING",
                keyColumn: "TimerSettingID",
                keyValue: 1,
                columns: new[] { "IsPreset", "Name" },
                values: new object[] { true, "Focused Study" });

            migrationBuilder.UpdateData(
                table: "TIMER_SETTING",
                keyColumn: "TimerSettingID",
                keyValue: 2,
                columns: new[] { "IsPreset", "Name" },
                values: new object[] { true, "Standard" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsPreset",
                table: "TIMER_SETTING");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "TIMER_SETTING");
        }
    }
}
