using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pacho.Migrations
{
    /// <inheritdoc />
    public partial class AddIsActiveToAnswersVII : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IsActive",
                table: "answers",
                newName: "is_active");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "is_active",
                table: "answers",
                newName: "IsActive");
        }
    }
}
