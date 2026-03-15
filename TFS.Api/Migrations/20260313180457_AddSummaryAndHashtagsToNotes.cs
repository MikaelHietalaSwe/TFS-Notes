using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TFS.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddSummaryAndHashtagsToNotes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Hashtags",
                table: "Notes",
                type: "jsonb",
                nullable: false,
                defaultValue: "[]");

            migrationBuilder.AddColumn<string>(
                name: "Summary",
                table: "Notes",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Hashtags",
                table: "Notes");

            migrationBuilder.DropColumn(
                name: "Summary",
                table: "Notes");
        }
    }
}
