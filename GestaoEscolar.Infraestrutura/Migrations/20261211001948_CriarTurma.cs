using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestaoEscolar.Infraestrutura.Migrations;

/// <inheritdoc />
public partial class _20261211001948_CriarTurma : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Turmas",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                Nome = table.Column<string>(type: "TEXT", nullable: false),
                AnoLetivo = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Turmas", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Turmas");
    }
}
