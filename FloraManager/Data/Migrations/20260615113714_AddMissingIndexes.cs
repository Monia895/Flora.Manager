using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FloraManager.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddMissingIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Plants_CommonName",
                table: "Plants",
                column: "CommonName");

            migrationBuilder.CreateIndex(
                name: "IX_CareTasks_ScheduledDate",
                table: "CareTasks",
                column: "ScheduledDate");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Plants_CommonName",
                table: "Plants");

            migrationBuilder.DropIndex(
                name: "IX_CareTasks_ScheduledDate",
                table: "CareTasks");
        }
    }
}
