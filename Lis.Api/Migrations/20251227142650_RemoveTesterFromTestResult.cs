using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lis.Api.Migrations
{
    /// <inheritdoc />
    public partial class RemoveTesterFromTestResult : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TestResults_Users_TesterId",
                table: "TestResults");

            migrationBuilder.DropIndex(
                name: "IX_TestResults_TesterId",
                table: "TestResults");

            migrationBuilder.DropColumn(
                name: "TesterId",
                table: "TestResults");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TesterId",
                table: "TestResults",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TestResults_TesterId",
                table: "TestResults",
                column: "TesterId");

            migrationBuilder.AddForeignKey(
                name: "FK_TestResults_Users_TesterId",
                table: "TestResults",
                column: "TesterId",
                principalTable: "Users",
                principalColumn: "Id");
        }
    }
}
