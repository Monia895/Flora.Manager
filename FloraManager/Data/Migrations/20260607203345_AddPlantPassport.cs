using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FloraManager.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPlantPassport : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PassportDocumentUrl",
                table: "Plants",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PassportDocumentUrl",
                table: "Plants");
        }
    }
}
