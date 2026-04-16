using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BaseDados.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddBleDevices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Estado",
                table: "DispositivosBLE",
                newName: "DeviceType");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DeviceType",
                table: "DispositivosBLE",
                newName: "Estado");
        }
    }
}
