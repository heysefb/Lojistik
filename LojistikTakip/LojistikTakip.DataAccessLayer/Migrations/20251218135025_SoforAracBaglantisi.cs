using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LojistikTakip.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class SoforAracBaglantisi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AracID",
                table: "Aracs",
                newName: "AracId");

            migrationBuilder.AddColumn<int>(
                name: "AracId",
                table: "Sofors",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Sofors_AracId",
                table: "Sofors",
                column: "AracId");

            migrationBuilder.AddForeignKey(
                name: "FK_Sofors_Aracs_AracId",
                table: "Sofors",
                column: "AracId",
                principalTable: "Aracs",
                principalColumn: "AracId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Sofors_Aracs_AracId",
                table: "Sofors");

            migrationBuilder.DropIndex(
                name: "IX_Sofors_AracId",
                table: "Sofors");

            migrationBuilder.DropColumn(
                name: "AracId",
                table: "Sofors");

            migrationBuilder.RenameColumn(
                name: "AracId",
                table: "Aracs",
                newName: "AracID");
        }
    }
}
