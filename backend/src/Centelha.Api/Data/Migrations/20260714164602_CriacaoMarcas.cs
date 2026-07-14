using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Centelha.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class CriacaoMarcas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Marcas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    CodigoErp = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Chave = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    MarkupPadraoColecao = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    MarkupPadraoEstoque = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    ValorMinimoPedido = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ParcelaMinima = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    QuantidadeMinima = table.Column<int>(type: "int", nullable: false),
                    CriadoEmUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AtualizadoEmUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Marcas", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Marcas_Chave",
                table: "Marcas",
                column: "Chave",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Marcas_CodigoErp",
                table: "Marcas",
                column: "CodigoErp",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Marcas");
        }
    }
}
