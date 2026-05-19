using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FloraManager.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddModelRelationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AssignedTo",
                table: "CareTasks");

            migrationBuilder.AddColumn<int>(
                name: "PlantId",
                table: "ObservationNotes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "AssignedToUserId",
                table: "CareTasks",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PlantId",
                table: "CareTasks",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "TaskProducts",
                columns: table => new
                {
                    CareTaskId = table.Column<int>(type: "int", nullable: false),
                    CareProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Unit = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Cost = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskProducts", x => new { x.CareTaskId, x.CareProductId });
                    table.ForeignKey(
                        name: "FK_TaskProducts_CareProducts_CareProductId",
                        column: x => x.CareProductId,
                        principalTable: "CareProducts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TaskProducts_CareTasks_CareTaskId",
                        column: x => x.CareTaskId,
                        principalTable: "CareTasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ObservationNotes_PlantId",
                table: "ObservationNotes",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_CareTasks_AssignedToUserId",
                table: "CareTasks",
                column: "AssignedToUserId");

            migrationBuilder.CreateIndex(
                name: "IX_CareTasks_PlantId",
                table: "CareTasks",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskProducts_CareProductId",
                table: "TaskProducts",
                column: "CareProductId");

            migrationBuilder.AddForeignKey(
                name: "FK_CareTasks_AspNetUsers_AssignedToUserId",
                table: "CareTasks",
                column: "AssignedToUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CareTasks_Plants_PlantId",
                table: "CareTasks",
                column: "PlantId",
                principalTable: "Plants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ObservationNotes_Plants_PlantId",
                table: "ObservationNotes",
                column: "PlantId",
                principalTable: "Plants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CareTasks_AspNetUsers_AssignedToUserId",
                table: "CareTasks");

            migrationBuilder.DropForeignKey(
                name: "FK_CareTasks_Plants_PlantId",
                table: "CareTasks");

            migrationBuilder.DropForeignKey(
                name: "FK_ObservationNotes_Plants_PlantId",
                table: "ObservationNotes");

            migrationBuilder.DropTable(
                name: "TaskProducts");

            migrationBuilder.DropIndex(
                name: "IX_ObservationNotes_PlantId",
                table: "ObservationNotes");

            migrationBuilder.DropIndex(
                name: "IX_CareTasks_AssignedToUserId",
                table: "CareTasks");

            migrationBuilder.DropIndex(
                name: "IX_CareTasks_PlantId",
                table: "CareTasks");

            migrationBuilder.DropColumn(
                name: "PlantId",
                table: "ObservationNotes");

            migrationBuilder.DropColumn(
                name: "AssignedToUserId",
                table: "CareTasks");

            migrationBuilder.DropColumn(
                name: "PlantId",
                table: "CareTasks");

            migrationBuilder.AddColumn<string>(
                name: "AssignedTo",
                table: "CareTasks",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);
        }
    }
}
