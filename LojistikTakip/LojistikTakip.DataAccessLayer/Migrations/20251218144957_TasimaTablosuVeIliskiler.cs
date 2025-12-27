using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LojistikTakip.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class TasimaTablosuVeIliskiler : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Tasimas",
                columns: table => new
                {
                    TasimaID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    YukTanim = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BaslangicNoktasi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BitisNoktasi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MusteriID = table.Column<int>(type: "int", nullable: false),
                    SoforID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tasimas", x => x.TasimaID);
                    table.ForeignKey(
                        name: "FK_Tasimas_Musteris_MusteriID",
                        column: x => x.MusteriID,
                        principalTable: "Musteris",
                        principalColumn: "MusteriID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Tasimas_Sofors_SoforID",
                        column: x => x.SoforID,
                        principalTable: "Sofors",
                        principalColumn: "SoforID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Tasimas_MusteriID",
                table: "Tasimas",
                column: "MusteriID");

            migrationBuilder.CreateIndex(
                name: "IX_Tasimas_SoforID",
                table: "Tasimas",
                column: "SoforID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Tasimas");
        }
    }
}
