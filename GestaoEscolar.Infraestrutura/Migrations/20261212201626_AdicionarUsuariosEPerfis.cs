using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestaoEscolar.Infraestrutura.Migrations;

/// <inheritdoc />
public partial class _20261212201626_AdicionarUsuariosEPerfis : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Usuarios",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                Nome = table.Column<string>(type: "TEXT", nullable: false),
                Email = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Usuarios", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "UsuarioPerfis",
            columns: table => new
            {
                Perfil = table.Column<int>(type: "INTEGER", nullable: false),
                UsuarioId = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UsuarioPerfis", x => new { x.UsuarioId, x.Perfil });
                table.ForeignKey(
                    name: "FK_UsuarioPerfis_Usuarios_UsuarioId",
                    column: x => x.UsuarioId,
                    principalTable: "Usuarios",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "UsuarioPerfis");

        migrationBuilder.DropTable(
            name: "Usuarios");
    }
}
