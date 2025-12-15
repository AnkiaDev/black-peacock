using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlackPeacock.Server.Migrations
{
    /// <inheritdoc />
    public partial class SyncModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "HomePageContents",
                keyColumn: "Id",
                keyValue: 1,
                column: "HeroTitle",
                value: "Welcome to The Black Peacock");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "HomePageContents",
                keyColumn: "Id",
                keyValue: 1,
                column: "HeroTitle",
                value: "Welcome to InkArt Studio");
        }
    }
}
