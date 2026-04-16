using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BaseDados.Api.Migrations
{
    /// <inheritdoc />
    public partial class CreatePreferenciasBLE : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UltimaLocalizacao",
                table: "DispositivosBLE");

            migrationBuilder.AddColumn<bool>(
                name: "Ativo",
                table: "DispositivosBLE",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "EventosBLE",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    DispositivoBLEId = table.Column<int>(type: "int", nullable: true),
                    Tipo = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Data = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventosBLE", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EventosBLE_DispositivosBLE_DispositivoBLEId",
                        column: x => x.DispositivoBLEId,
                        principalTable: "DispositivosBLE",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EventosBLE_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "PreferenciasBLE",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    RssiLimite = table.Column<int>(type: "int", nullable: false),
                    TempoPerdaSegundos = table.Column<int>(type: "int", nullable: false),
                    AlertaCriticoAtivo = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PreferenciasBLE", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PreferenciasBLE_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_EventosBLE_DispositivoBLEId",
                table: "EventosBLE",
                column: "DispositivoBLEId");

            migrationBuilder.CreateIndex(
                name: "IX_EventosBLE_UserId",
                table: "EventosBLE",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_PreferenciasBLE_UserId",
                table: "PreferenciasBLE",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EventosBLE");

            migrationBuilder.DropTable(
                name: "PreferenciasBLE");

            migrationBuilder.DropColumn(
                name: "Ativo",
                table: "DispositivosBLE");

            migrationBuilder.AddColumn<string>(
                name: "UltimaLocalizacao",
                table: "DispositivosBLE",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");
        }
    }
}
