using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "configuracoes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    meta_catalogo_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    meta_access_token = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    meta_api_versao = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    marca = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    tipo_fonte = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    olx_url = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    feed_xml_url = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    max_paginas = table.Column<int>(type: "integer", nullable: false),
                    buscar_detalhes = table.Column<bool>(type: "boolean", nullable: false),
                    sincronizacao_automatica = table.Column<bool>(type: "boolean", nullable: false),
                    intervalo_minutos = table.Column<int>(type: "integer", nullable: false),
                    ultima_execucao_automatica_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    atualizado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ativo = table.Column<bool>(type: "boolean", nullable: false),
                    criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_configuracoes", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "imoveis",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    codigo_olx = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    titulo = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    descricao = table.Column<string>(type: "text", nullable: true),
                    preco = table.Column<decimal>(type: "numeric(14,2)", precision: 14, scale: 2, nullable: true),
                    tipo_negocio = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    tipo_imovel = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: true),
                    cidade = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    bairro = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    uf = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    quartos = table.Column<int>(type: "integer", nullable: true),
                    banheiros = table.Column<int>(type: "integer", nullable: true),
                    vagas = table.Column<int>(type: "integer", nullable: true),
                    area_m2 = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    url_anuncio = table.Column<string>(type: "character varying(600)", maxLength: 600, nullable: false),
                    imagens = table.Column<List<string>>(type: "text[]", nullable: false),
                    titulo_personalizado = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    descricao_personalizada = table.Column<string>(type: "text", nullable: true),
                    preco_personalizado = table.Column<decimal>(type: "numeric(14,2)", precision: 14, scale: 2, nullable: true),
                    sincronizar_no_catalogo = table.Column<bool>(type: "boolean", nullable: false),
                    removido_na_olx = table.Column<bool>(type: "boolean", nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    hash_conteudo = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    hash_enviado = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    ultima_importacao_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ultima_sincronizacao_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ultimo_erro = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    atualizado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    retailer_id_vinculado = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    retailer_id_anterior = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ativo = table.Column<bool>(type: "boolean", nullable: false),
                    criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_imoveis", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "sincronizacao_logs",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tipo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    automatica = table.Column<bool>(type: "boolean", nullable: false),
                    iniciado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    finalizado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    sucesso = table.Column<bool>(type: "boolean", nullable: false),
                    lidos = table.Column<int>(type: "integer", nullable: false),
                    novos = table.Column<int>(type: "integer", nullable: false),
                    atualizados = table.Column<int>(type: "integer", nullable: false),
                    removidos = table.Column<int>(type: "integer", nullable: false),
                    erros = table.Column<int>(type: "integer", nullable: false),
                    mensagem = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    handles_lote = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    ativo = table.Column<bool>(type: "boolean", nullable: false),
                    criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_sincronizacao_logs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "usuarios",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    nome = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    login = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    senha_hash = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ativo = table.Column<bool>(type: "boolean", nullable: false),
                    criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_usuarios", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_imoveis_codigo_olx",
                table: "imoveis",
                column: "codigo_olx",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_imoveis_status",
                table: "imoveis",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "ix_sincronizacao_logs_iniciado_em",
                table: "sincronizacao_logs",
                column: "iniciado_em");

            migrationBuilder.CreateIndex(
                name: "ix_usuarios_login",
                table: "usuarios",
                column: "login",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "configuracoes");

            migrationBuilder.DropTable(
                name: "imoveis");

            migrationBuilder.DropTable(
                name: "sincronizacao_logs");

            migrationBuilder.DropTable(
                name: "usuarios");
        }
    }
}
