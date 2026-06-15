using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FloraManager.Data.Migrations
{
    /// <inheritdoc />
    public partial class RemoveRedundantRequirementsFromPlant : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LightRequirements",
                table: "Plants");

            migrationBuilder.DropColumn(
                name: "WaterRequirements",
                table: "Plants");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "LightRequirements",
                table: "Plants",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WaterRequirements",
                table: "Plants",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);
        }
    }
}
