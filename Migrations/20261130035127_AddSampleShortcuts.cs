using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PersonalDashboard.Migrations
{
    /// <inheritdoc />
    public partial class AddSampleShortcuts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "SHORTCUT",
                columns: new[] { "ShortcutID", "DisplayOrder", "Icon", "Name", "URL" },
                values: new object[,]
                {
                    { 1, 1, "Shortcut1.jpg", "Math Help", "https://www.khanacademy.org/math/algebra-basics" },
                    { 2, 6, "Shortcut6.jpg", "Youtube", "https://www.youtube.com/" },
                    { 3, 11, "Shortcut4.jpg", "Games", "https://www.coolmathgames.com/" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "SHORTCUT",
                keyColumn: "ShortcutID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "SHORTCUT",
                keyColumn: "ShortcutID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "SHORTCUT",
                keyColumn: "ShortcutID",
                keyValue: 3);
        }
    }
}
