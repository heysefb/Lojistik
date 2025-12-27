using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LojistikTakip.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class SoforZamanlariVeKm : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "TeslimZamani",
                table: "Tasimas",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "YolaCikisZamani",
                table: "Tasimas",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "YuklemeZamani",
                table: "Tasimas",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TeslimZamani",
                table: "Tasimas");

            migrationBuilder.DropColumn(
                name: "YolaCikisZamani",
                table: "Tasimas");

            migrationBuilder.DropColumn(
                name: "YuklemeZamani",
                table: "Tasimas");
        }
    }
}
