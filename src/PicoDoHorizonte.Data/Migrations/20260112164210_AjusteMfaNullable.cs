using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PicoDoHorizonte.Data.Migrations
{
    /// <inheritdoc />
    public partial class AjusteMfaNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "MfaCodigo",
                table: "Usuarios",
                type: "varchar(6)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(6)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "MfaCodigo",
                table: "Usuarios",
                type: "varchar(6)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(6)",
                oldNullable: true);
        }
    }
}
