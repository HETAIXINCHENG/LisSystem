using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lis.Api.Migrations
{
    /// <inheritdoc />
    public partial class Department_1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TemplateConfig",
                table: "ReportTemplates",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TemplateConfig",
                table: "ReportTemplates");
        }
    }
}
