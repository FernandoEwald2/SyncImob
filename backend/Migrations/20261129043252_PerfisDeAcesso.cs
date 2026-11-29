using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class PerfisDeAcesso : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "perfis",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    nome = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    descricao = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    menus = table.Column<List<string>>(type: "text[]", nullable: false),
                    sistema = table.Column<bool>(type: "boolean", nullable: false),
                    ativo = table.Column<bool>(type: "boolean", nullable: false),
                    criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_perfis", x => x.id);
                });

            // Perfil Administrador (do sistema, vê tudo). Os usuários que já existiam passam a ter esse perfil.
            migrationBuilder.Sql(@"INSERT INTO perfis (id, nome, descricao, menus, sistema, ativo, criado_em)
                VALUES ('a0000000-0000-4000-8000-000000000001', 'Administrador', 'Acesso a todos os menus. Perfil do sistema.',
                        ARRAY['dashboard','imoveis','catalogo','sincronizacoes','configuracoes','usuarios'], true, true, now());");

            migrationBuilder.AddColumn<Guid>(
                name: "perfil_id",
                table: "usuarios",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("a0000000-0000-4000-8000-000000000001"));

            migrationBuilder.CreateIndex(
                name: "ix_usuarios_perfil_id",
                table: "usuarios",
                column: "perfil_id");

            migrationBuilder.CreateIndex(
                name: "ix_perfis_nome",
                table: "perfis",
                column: "nome",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "fk_usuarios_perfis_perfil_id",
                table: "usuarios",
                column: "perfil_id",
                principalTable: "perfis",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_usuarios_perfis_perfil_id",
                table: "usuarios");

            migrationBuilder.DropTable(
                name: "perfis");

            migrationBuilder.DropIndex(
                name: "ix_usuarios_perfil_id",
                table: "usuarios");

            migrationBuilder.DropColumn(
                name: "perfil_id",
                table: "usuarios");
        }
    }
}
