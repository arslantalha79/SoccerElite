using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SoccerElite.Migrations
{
    /// <inheritdoc />
    public partial class AddTacticsAndFirstEleven : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Formation",
                table: "Teams",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TacticalStyle",
                table: "Teams",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TeamRating",
                table: "Teams",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsFirstEleven",
                table: "Players",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Formation",
                table: "Teams");

            migrationBuilder.DropColumn(
                name: "TacticalStyle",
                table: "Teams");

            migrationBuilder.DropColumn(
                name: "TeamRating",
                table: "Teams");

            migrationBuilder.DropColumn(
                name: "IsFirstEleven",
                table: "Players");
        }
    }
}
