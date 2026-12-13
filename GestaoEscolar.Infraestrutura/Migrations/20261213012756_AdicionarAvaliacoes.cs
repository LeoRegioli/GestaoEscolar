using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestaoEscolar.Infraestrutura.Migrations;

/// <inheritdoc />
public partial class _20261213012756_AdicionarAvaliacoes : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Avaliacoes",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                Titulo = table.Column<string>(type: "TEXT", nullable: false),
                Categoria = table.Column<int>(type: "INTEGER", nullable: false),
                Bimestre = table.Column<int>(type: "INTEGER", nullable: false),
                DisciplinaId = table.Column<Guid>(type: "TEXT", nullable: false),
                TurmaId = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Avaliacoes", x => x.Id);
                table.ForeignKey(
                    name: "FK_Avaliacoes_OfertasDisciplinas_TurmaId_DisciplinaId",
                    columns: x => new { x.TurmaId, x.DisciplinaId },
                    principalTable: "OfertasDisciplinas",
                    principalColumns: new[] { "TurmaId", "DisciplinaId" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Avaliacoes_TurmaId_DisciplinaId",
            table: "Avaliacoes",
            columns: new[] { "TurmaId", "DisciplinaId" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Avaliacoes");
    }
}
