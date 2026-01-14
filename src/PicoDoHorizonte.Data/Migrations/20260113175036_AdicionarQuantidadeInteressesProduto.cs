using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PicoDoHorizonte.Data.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarQuantidadeInteressesProduto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "QuantidadeInteresses",
                table: "Produtos",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "QuantidadeInteresses",
                table: "Produtos");
        }
    }
}
