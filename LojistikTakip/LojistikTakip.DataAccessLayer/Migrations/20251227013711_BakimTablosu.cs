using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LojistikTakip.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class BakimTablosu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BakimArasi",
                table: "Aracs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Guncelkm",
                table: "Aracs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SonBakimkm",
                table: "Aracs",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BakimArasi",
                table: "Aracs");

            migrationBuilder.DropColumn(
                name: "Guncelkm",
                table: "Aracs");

            migrationBuilder.DropColumn(
                name: "SonBakimkm",
                table: "Aracs");
        }
    }
}
