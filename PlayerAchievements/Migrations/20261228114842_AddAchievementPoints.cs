using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PlayerAchievements.Migrations
{
    /// <inheritdoc />
    public partial class AddAchievementPoints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Points",
                table: "Achievement",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Points",
                table: "Achievement");
        }
    }
}
