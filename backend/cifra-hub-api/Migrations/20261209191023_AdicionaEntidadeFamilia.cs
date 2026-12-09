using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace cifra_hub_api.Migrations
{
    /// <inheritdoc />
    public partial class AdicionaEntidadeFamilia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "familia_id",
                table: "usuarios",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "familias",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nome = table.Column<string>(type: "text", nullable: false),
                    codigo_convite = table.Column<string>(type: "text", nullable: false),
                    criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_familias", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_usuarios_familia_id",
                table: "usuarios",
                column: "familia_id");

            migrationBuilder.CreateIndex(
                name: "ix_familias_codigo_convite",
                table: "familias",
                column: "codigo_convite",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "fk_usuarios_familias_familia_id",
                table: "usuarios",
                column: "familia_id",
                principalTable: "familias",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_usuarios_familias_familia_id",
                table: "usuarios");

            migrationBuilder.DropTable(
                name: "familias");

            migrationBuilder.DropIndex(
                name: "ix_usuarios_familia_id",
                table: "usuarios");

            migrationBuilder.DropColumn(
                name: "familia_id",
                table: "usuarios");
        }
    }
}
