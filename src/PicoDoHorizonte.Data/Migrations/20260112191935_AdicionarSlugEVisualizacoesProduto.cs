using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PicoDoHorizonte.Data.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarSlugEVisualizacoesProduto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "QuantidadeVisualizacoes",
                table: "Produtos",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "Produtos",
                type: "varchar(200)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Produtos_Slug",
                table: "Produtos",
                column: "Slug",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Produtos_Slug",
                table: "Produtos");

            migrationBuilder.DropColumn(
                name: "QuantidadeVisualizacoes",
                table: "Produtos");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "Produtos");
        }
    }
}
