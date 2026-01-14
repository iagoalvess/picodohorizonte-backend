using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PicoDoHorizonte.Data.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarVolumeETeorAlcoolicoProduto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "TeorAlcoolico",
                table: "Produtos",
                type: "numeric(5,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Volume",
                table: "Produtos",
                type: "varchar(20)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TeorAlcoolico",
                table: "Produtos");

            migrationBuilder.DropColumn(
                name: "Volume",
                table: "Produtos");
        }
    }
}
