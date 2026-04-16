using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BaseDados.Api.Migrations
{
    /// <inheritdoc />
    public partial class CreateDispositivoBLE : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CartaoFisicoId",
                table: "DispositivosBLE");

            migrationBuilder.DropColumn(
                name: "Tipo",
                table: "DispositivosBLE");

            migrationBuilder.AlterColumn<string>(
                name: "UltimaLocalizacao",
                table: "DispositivosBLE",
                type: "longtext",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_DispositivosBLE_UserId",
                table: "DispositivosBLE",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_DispositivosBLE_Users_UserId",
                table: "DispositivosBLE",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DispositivosBLE_Users_UserId",
                table: "DispositivosBLE");

            migrationBuilder.DropIndex(
                name: "IX_DispositivosBLE_UserId",
                table: "DispositivosBLE");

            migrationBuilder.UpdateData(
                table: "DispositivosBLE",
                keyColumn: "UltimaLocalizacao",
                keyValue: null,
                column: "UltimaLocalizacao",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "UltimaLocalizacao",
                table: "DispositivosBLE",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "CartaoFisicoId",
                table: "DispositivosBLE",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Tipo",
                table: "DispositivosBLE",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");
        }
    }
}
