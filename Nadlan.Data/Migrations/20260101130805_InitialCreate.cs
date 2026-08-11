using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Nadlan.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BrokerId",
                table: "Assets",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PropertyOwnerId",
                table: "Assets",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Assets_BrokerId",
                table: "Assets",
                column: "BrokerId");

            migrationBuilder.CreateIndex(
                name: "IX_Assets_PropertyOwnerId",
                table: "Assets",
                column: "PropertyOwnerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Assets_Brokers_BrokerId",
                table: "Assets",
                column: "BrokerId",
                principalTable: "Brokers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Assets_Properties_PropertyOwnerId",
                table: "Assets",
                column: "PropertyOwnerId",
                principalTable: "Properties",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Assets_Brokers_BrokerId",
                table: "Assets");

            migrationBuilder.DropForeignKey(
                name: "FK_Assets_Properties_PropertyOwnerId",
                table: "Assets");

            migrationBuilder.DropIndex(
                name: "IX_Assets_BrokerId",
                table: "Assets");

            migrationBuilder.DropIndex(
                name: "IX_Assets_PropertyOwnerId",
                table: "Assets");

            migrationBuilder.DropColumn(
                name: "BrokerId",
                table: "Assets");

            migrationBuilder.DropColumn(
                name: "PropertyOwnerId",
                table: "Assets");
        }
    }
}
