using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LojistikTakip.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class TasimaMasraflarSutun : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Masraflar",
                table: "Tasimas",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Masraflar",
                table: "Tasimas");
        }
    }
}
