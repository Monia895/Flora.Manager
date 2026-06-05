using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FloraManager.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPlantSpeciesRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Species",
                table: "Plants");

            migrationBuilder.AddColumn<int>(
                name: "PlantSpeciesId",
                table: "Plants",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "PlantSpecies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LatinName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    LightRequirements = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    WaterRequirements = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DefaultImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlantSpecies", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Plants_PlantSpeciesId",
                table: "Plants",
                column: "PlantSpeciesId");

            migrationBuilder.AddForeignKey(
                name: "FK_Plants_PlantSpecies_PlantSpeciesId",
                table: "Plants",
                column: "PlantSpeciesId",
                principalTable: "PlantSpecies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Plants_PlantSpecies_PlantSpeciesId",
                table: "Plants");

            migrationBuilder.DropTable(
                name: "PlantSpecies");

            migrationBuilder.DropIndex(
                name: "IX_Plants_PlantSpeciesId",
                table: "Plants");

            migrationBuilder.DropColumn(
                name: "PlantSpeciesId",
                table: "Plants");

            migrationBuilder.AddColumn<string>(
                name: "Species",
                table: "Plants",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);
        }
    }
}
