using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BaseDados.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddCriadoEmToDispositivosBLE : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Descricao",
                table: "EventosBLE",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "Rssi",
                table: "EventosBLE",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CriadoEm",
                table: "DispositivosBLE",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "UltimaVezVisto",
                table: "DispositivosBLE",
                type: "datetime(6)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Descricao",
                table: "EventosBLE");

            migrationBuilder.DropColumn(
                name: "Rssi",
                table: "EventosBLE");

            migrationBuilder.DropColumn(
                name: "CriadoEm",
                table: "DispositivosBLE");

            migrationBuilder.DropColumn(
                name: "UltimaVezVisto",
                table: "DispositivosBLE");
        }
    }
}
