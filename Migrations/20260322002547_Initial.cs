using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EstacaoMovelClaro.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cidades",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Codigo = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cidades", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Clientes",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clientes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EstacoesEntrega",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CidadeId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstacoesEntrega", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EstacoesEntrega_Cidades_CidadeId",
                        column: x => x.CidadeId,
                        principalTable: "Cidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EstacoesCliente",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Codigo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ClienteId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstacoesCliente", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EstacoesCliente_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "InstanciasAcesso",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NumeroInstancia = table.Column<int>(type: "int", nullable: false),
                    Caminho = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Banda = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    EstacaoEntregaId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InstanciasAcesso", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InstanciasAcesso_EstacoesEntrega_EstacaoEntregaId",
                        column: x => x.EstacaoEntregaId,
                        principalTable: "EstacoesEntrega",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "InterfacesPorta",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Porta = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Posicao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PosZte = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ip = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InstanciaAcessoId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InterfacesPorta", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InterfacesPorta_InstanciasAcesso_InstanciaAcessoId",
                        column: x => x.InstanciaAcessoId,
                        principalTable: "InstanciasAcesso",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Designacoes",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Data = table.Column<DateOnly>(type: "date", nullable: false),
                    Vel = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Oswf = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Cir = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Designacao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InterfacePortaId = table.Column<long>(type: "bigint", nullable: false),
                    ClienteId = table.Column<long>(type: "bigint", nullable: false),
                    EstacaoClienteId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Designacoes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Designacoes_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Designacoes_EstacoesCliente_EstacaoClienteId",
                        column: x => x.EstacaoClienteId,
                        principalTable: "EstacoesCliente",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Designacoes_InterfacesPorta_InterfacePortaId",
                        column: x => x.InterfacePortaId,
                        principalTable: "InterfacesPorta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Designacoes_ClienteId",
                table: "Designacoes",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Designacoes_EstacaoClienteId",
                table: "Designacoes",
                column: "EstacaoClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Designacoes_InterfacePortaId",
                table: "Designacoes",
                column: "InterfacePortaId");

            migrationBuilder.CreateIndex(
                name: "IX_EstacoesCliente_ClienteId",
                table: "EstacoesCliente",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_EstacoesEntrega_CidadeId",
                table: "EstacoesEntrega",
                column: "CidadeId");

            migrationBuilder.CreateIndex(
                name: "IX_InstanciasAcesso_EstacaoEntregaId",
                table: "InstanciasAcesso",
                column: "EstacaoEntregaId");

            migrationBuilder.CreateIndex(
                name: "IX_InterfacesPorta_InstanciaAcessoId",
                table: "InterfacesPorta",
                column: "InstanciaAcessoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Designacoes");

            migrationBuilder.DropTable(
                name: "EstacoesCliente");

            migrationBuilder.DropTable(
                name: "InterfacesPorta");

            migrationBuilder.DropTable(
                name: "Clientes");

            migrationBuilder.DropTable(
                name: "InstanciasAcesso");

            migrationBuilder.DropTable(
                name: "EstacoesEntrega");

            migrationBuilder.DropTable(
                name: "Cidades");
        }
    }
}
