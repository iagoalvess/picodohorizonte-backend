using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PicoDoHorizonte.Data.Migrations
{
    /// <inheritdoc />
    public partial class ProdutoAnalyticsTemporalidade : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "QuantidadeInteresses",
                table: "Produtos");

            migrationBuilder.DropColumn(
                name: "QuantidadeVisualizacoes",
                table: "Produtos");

            migrationBuilder.CreateTable(
                name: "ProdutoAnalytics",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProdutoId = table.Column<Guid>(type: "uuid", nullable: false),
                    DataEvento = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    TipoEvento = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProdutoAnalytics", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProdutoAnalytics_Produtos_ProdutoId",
                        column: x => x.ProdutoId,
                        principalTable: "Produtos",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProdutoAnalytics_ProdutoId",
                table: "ProdutoAnalytics",
                column: "ProdutoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProdutoAnalytics");

            migrationBuilder.AddColumn<int>(
                name: "QuantidadeInteresses",
                table: "Produtos",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "QuantidadeVisualizacoes",
                table: "Produtos",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }
    }
}
