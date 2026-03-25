using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EstacaoMovelClaro.Migrations
{
    /// <inheritdoc />
    public partial class RemoveEstacaoEntregaIdFromEstacaoCliente : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EstacoesCliente_EstacoesEntrega_EstacaoEntregaId",
                table: "EstacoesCliente");

            migrationBuilder.DropIndex(
                name: "IX_EstacoesCliente_EstacaoEntregaId",
                table: "EstacoesCliente");

            migrationBuilder.DropColumn(
                name: "EstacaoEntregaId",
                table: "EstacoesCliente");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "EstacaoEntregaId",
                table: "EstacoesCliente",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_EstacoesCliente_EstacaoEntregaId",
                table: "EstacoesCliente",
                column: "EstacaoEntregaId");

            migrationBuilder.AddForeignKey(
                name: "FK_EstacoesCliente_EstacoesEntrega_EstacaoEntregaId",
                table: "EstacoesCliente",
                column: "EstacaoEntregaId",
                principalTable: "EstacoesEntrega",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
