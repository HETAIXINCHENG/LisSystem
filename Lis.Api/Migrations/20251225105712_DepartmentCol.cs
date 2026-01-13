using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lis.Api.Migrations
{
    /// <inheritdoc />
    public partial class DepartmentCol : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Director",
                table: "Departments");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Director",
                table: "Departments",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);
        }
    }
}
