using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BaseDados.Api.Migrations
{
    /// <inheritdoc />
    public partial class RemoverCartoesAtivos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CartoesAtivos");

            migrationBuilder.AddColumn<bool>(
                name: "Bloqueado",
                table: "CartoesVirtuais",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Token",
                table: "CartoesVirtuais",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Bloqueado",
                table: "CartoesVirtuais");

            migrationBuilder.DropColumn(
                name: "Token",
                table: "CartoesVirtuais");

            migrationBuilder.CreateTable(
                name: "CartoesAtivos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    CartaoVirtualId = table.Column<int>(type: "int", nullable: false),
                    DataAtivacao = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CartoesAtivos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CartoesAtivos_CartoesVirtuais_CartaoVirtualId",
                        column: x => x.CartaoVirtualId,
                        principalTable: "CartoesVirtuais",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_CartoesAtivos_CartaoVirtualId",
                table: "CartoesAtivos",
                column: "CartaoVirtualId");
        }
    }
}
