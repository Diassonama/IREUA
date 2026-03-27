using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IREUA.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Eventos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Titulo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DataInicio = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    DataFim = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    Local = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    Recorrente = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Eventos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MembrosLideranca",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Cargo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    OrdemExibicao = table.Column<int>(type: "int", nullable: false),
                    FotoUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BiografiaCurta = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RedesSociaisJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ativo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MembrosLideranca", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PedidosOracao",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NomeSolicitante = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Pedido = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DataEnvio = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Atendido = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PedidosOracao", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Rubricas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Titulo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Conteudo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReferenciaBiblica = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DataPublicacao = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    AutorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    Categoria = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rubricas", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Eventos_Ativo",
                table: "Eventos",
                column: "Ativo");

            migrationBuilder.CreateIndex(
                name: "IX_Eventos_DataInicio",
                table: "Eventos",
                column: "DataInicio");

            migrationBuilder.CreateIndex(
                name: "IX_MembrosLideranca_OrdemExibicao",
                table: "MembrosLideranca",
                column: "OrdemExibicao");

            migrationBuilder.CreateIndex(
                name: "IX_PedidosOracao_Atendido",
                table: "PedidosOracao",
                column: "Atendido");

            migrationBuilder.CreateIndex(
                name: "IX_Rubricas_Ativo",
                table: "Rubricas",
                column: "Ativo");

            migrationBuilder.CreateIndex(
                name: "IX_Rubricas_DataPublicacao",
                table: "Rubricas",
                column: "DataPublicacao");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Eventos");

            migrationBuilder.DropTable(
                name: "MembrosLideranca");

            migrationBuilder.DropTable(
                name: "PedidosOracao");

            migrationBuilder.DropTable(
                name: "Rubricas");
        }
    }
}
