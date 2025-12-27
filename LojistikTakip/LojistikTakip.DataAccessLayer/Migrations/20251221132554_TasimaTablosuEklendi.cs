using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LojistikTakip.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class TasimaTablosuEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tasimas_Sofors_SoforID",
                table: "Tasimas");

            migrationBuilder.AlterColumn<int>(
                name: "SoforID",
                table: "Tasimas",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "Agirlik",
                table: "Tasimas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "IslemDurumu",
                table: "Tasimas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_Tasimas_Sofors_SoforID",
                table: "Tasimas",
                column: "SoforID",
                principalTable: "Sofors",
                principalColumn: "SoforID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tasimas_Sofors_SoforID",
                table: "Tasimas");

            migrationBuilder.DropColumn(
                name: "Agirlik",
                table: "Tasimas");

            migrationBuilder.DropColumn(
                name: "IslemDurumu",
                table: "Tasimas");

            migrationBuilder.AlterColumn<int>(
                name: "SoforID",
                table: "Tasimas",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Tasimas_Sofors_SoforID",
                table: "Tasimas",
                column: "SoforID",
                principalTable: "Sofors",
                principalColumn: "SoforID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
