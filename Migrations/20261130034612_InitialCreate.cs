using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PersonalDashboard.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SHORTCUT",
                columns: table => new
                {
                    ShortcutID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    URL = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Icon = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SHORTCUT", x => x.ShortcutID);
                });

            migrationBuilder.CreateTable(
                name: "TASK",
                columns: table => new
                {
                    TaskID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsCompleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TASK", x => x.TaskID);
                });

            migrationBuilder.CreateTable(
                name: "TIMER_SETTING",
                columns: table => new
                {
                    TimerSettingID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkDurationMinutes = table.Column<int>(type: "int", nullable: false),
                    ShortBreakMinutes = table.Column<int>(type: "int", nullable: false),
                    LongBreakMinutes = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TIMER_SETTING", x => x.TimerSettingID);
                });

            migrationBuilder.CreateTable(
                name: "CALENDAR_EVENT",
                columns: table => new
                {
                    EventID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    StartDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TaskID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CALENDAR_EVENT", x => x.EventID);
                    table.ForeignKey(
                        name: "FK_CALENDAR_EVENT_TASK_TaskID",
                        column: x => x.TaskID,
                        principalTable: "TASK",
                        principalColumn: "TaskID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "TASK_SHORTCUT",
                columns: table => new
                {
                    TaskID = table.Column<int>(type: "int", nullable: false),
                    ShortcutID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TASK_SHORTCUT", x => new { x.TaskID, x.ShortcutID });
                    table.ForeignKey(
                        name: "FK_TASK_SHORTCUT_SHORTCUT_ShortcutID",
                        column: x => x.ShortcutID,
                        principalTable: "SHORTCUT",
                        principalColumn: "ShortcutID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TASK_SHORTCUT_TASK_TaskID",
                        column: x => x.TaskID,
                        principalTable: "TASK",
                        principalColumn: "TaskID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EVENT_SHORTCUT",
                columns: table => new
                {
                    EventID = table.Column<int>(type: "int", nullable: false),
                    ShortcutID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EVENT_SHORTCUT", x => new { x.EventID, x.ShortcutID });
                    table.ForeignKey(
                        name: "FK_EVENT_SHORTCUT_CALENDAR_EVENT_EventID",
                        column: x => x.EventID,
                        principalTable: "CALENDAR_EVENT",
                        principalColumn: "EventID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EVENT_SHORTCUT_SHORTCUT_ShortcutID",
                        column: x => x.ShortcutID,
                        principalTable: "SHORTCUT",
                        principalColumn: "ShortcutID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CALENDAR_EVENT_TaskID",
                table: "CALENDAR_EVENT",
                column: "TaskID");

            migrationBuilder.CreateIndex(
                name: "IX_EVENT_SHORTCUT_ShortcutID",
                table: "EVENT_SHORTCUT",
                column: "ShortcutID");

            migrationBuilder.CreateIndex(
                name: "IX_TASK_SHORTCUT_ShortcutID",
                table: "TASK_SHORTCUT",
                column: "ShortcutID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EVENT_SHORTCUT");

            migrationBuilder.DropTable(
                name: "TASK_SHORTCUT");

            migrationBuilder.DropTable(
                name: "TIMER_SETTING");

            migrationBuilder.DropTable(
                name: "CALENDAR_EVENT");

            migrationBuilder.DropTable(
                name: "SHORTCUT");

            migrationBuilder.DropTable(
                name: "TASK");
        }
    }
}
