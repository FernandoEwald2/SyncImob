using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class EmailRecuperacaoSenha : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "email",
                table: "usuarios",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "token_recuperacao_expira_em",
                table: "usuarios",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "token_recuperacao_hash",
                table: "usuarios",
                type: "bytea",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "versao_sessao",
                table: "usuarios",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "ix_usuarios_email",
                table: "usuarios",
                column: "email",
                unique: true,
                filter: "email IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_usuarios_token_recuperacao_hash",
                table: "usuarios",
                column: "token_recuperacao_hash",
                filter: "token_recuperacao_hash IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_usuarios_email",
                table: "usuarios");

            migrationBuilder.DropIndex(
                name: "ix_usuarios_token_recuperacao_hash",
                table: "usuarios");

            migrationBuilder.DropColumn(
                name: "email",
                table: "usuarios");

            migrationBuilder.DropColumn(
                name: "token_recuperacao_expira_em",
                table: "usuarios");

            migrationBuilder.DropColumn(
                name: "token_recuperacao_hash",
                table: "usuarios");

            migrationBuilder.DropColumn(
                name: "versao_sessao",
                table: "usuarios");
        }
    }
}
