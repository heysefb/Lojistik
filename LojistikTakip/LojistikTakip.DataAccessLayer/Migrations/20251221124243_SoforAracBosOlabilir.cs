using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LojistikTakip.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class SoforAracBosOlabilir : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Sofors_Aracs_AracId",
                table: "Sofors");

            migrationBuilder.AlterColumn<int>(
                name: "AracId",
                table: "Sofors",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Sofors_Aracs_AracId",
                table: "Sofors",
                column: "AracId",
                principalTable: "Aracs",
                principalColumn: "AracId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Sofors_Aracs_AracId",
                table: "Sofors");

            migrationBuilder.AlterColumn<int>(
                name: "AracId",
                table: "Sofors",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Sofors_Aracs_AracId",
                table: "Sofors",
                column: "AracId",
                principalTable: "Aracs",
                principalColumn: "AracId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
