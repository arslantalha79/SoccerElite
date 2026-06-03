using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SoccerElite.Migrations
{
    /// <inheritdoc />
    public partial class AddPlayMentality : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PlayMentality",
                table: "Teams",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PlayMentality",
                table: "Teams");
        }
    }
}
