using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ScamDetector_JuliaMuscat_ADS6._3A.Migrations
{
    /// <inheritdoc />
    public partial class RemoveAdditionalColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Content",
                table: "ScreenshotChecks");

            migrationBuilder.DropColumn(
                name: "Heading",
                table: "ScreenshotChecks");

            migrationBuilder.DropColumn(
                name: "PageTitle",
                table: "ScreenshotChecks");

            migrationBuilder.RenameColumn(
                name: "UserID",
                table: "ScreenshotChecks",
                newName: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "ScreenshotChecks",
                newName: "UserID");

            migrationBuilder.AddColumn<string>(
                name: "Content",
                table: "ScreenshotChecks",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Heading",
                table: "ScreenshotChecks",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PageTitle",
                table: "ScreenshotChecks",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
