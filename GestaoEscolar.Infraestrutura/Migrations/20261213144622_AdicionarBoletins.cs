using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestaoEscolar.Infraestrutura.Migrations;

/// <inheritdoc />
public partial class _20261213144622_AdicionarBoletins : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Boletins",
            columns: table => new
            {
                AlunoId = table.Column<Guid>(type: "TEXT", nullable: false),
                AnoLetivo = table.Column<int>(type: "INTEGER", nullable: false),
                Bimestre = table.Column<int>(type: "INTEGER", nullable: false),
                DataPublicacao = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                ResultadosPublicados = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Boletins", x => new { x.AlunoId, x.AnoLetivo, x.Bimestre });
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Boletins");
    }
}
