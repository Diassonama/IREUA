using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IREUA.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddComunidades : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Comunidades",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Slogan = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Descricao = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QtdPastores = table.Column<int>(type: "int", nullable: false),
                    QtdProfetas = table.Column<int>(type: "int", nullable: false),
                    QtdMembros = table.Column<int>(type: "int", nullable: false),
                    CapacidadeAssentos = table.Column<int>(type: "int", nullable: false),
                    EnderecoCompleto = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Latitude = table.Column<decimal>(type: "decimal(10,8)", precision: 10, scale: 8, nullable: false),
                    Longitude = table.Column<decimal>(type: "decimal(11,8)", precision: 11, scale: 8, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RedesSociaisJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QrCodeDizimosUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DataCriacao = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comunidades", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GaleriaFotos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Url = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Legenda = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ComunidadeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GaleriaFotos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GaleriaFotos_Comunidades_ComunidadeId",
                        column: x => x.ComunidadeId,
                        principalTable: "Comunidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UnidadesIgreja",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ComunidadeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TipoUnidade = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    LiderResponsavel = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    EnderecoUnidade = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Latitude = table.Column<decimal>(type: "decimal(10,8)", precision: 10, scale: 8, nullable: false),
                    Longitude = table.Column<decimal>(type: "decimal(11,8)", precision: 11, scale: 8, nullable: false),
                    QtdMembros = table.Column<int>(type: "int", nullable: false),
                    HorarioCultosJson = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UnidadesIgreja", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UnidadesIgreja_Comunidades_ComunidadeId",
                        column: x => x.ComunidadeId,
                        principalTable: "Comunidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Comunidades_Status",
                table: "Comunidades",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_GaleriaFotos_ComunidadeId",
                table: "GaleriaFotos",
                column: "ComunidadeId");

            migrationBuilder.CreateIndex(
                name: "IX_UnidadesIgreja_ComunidadeId",
                table: "UnidadesIgreja",
                column: "ComunidadeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GaleriaFotos");

            migrationBuilder.DropTable(
                name: "UnidadesIgreja");

            migrationBuilder.DropTable(
                name: "Comunidades");
        }
    }
}
