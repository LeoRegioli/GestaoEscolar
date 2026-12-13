using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestaoEscolar.Infraestrutura.Migrations;

/// <inheritdoc />
public partial class _20261212011552_AdicionarOfertasDisciplinas : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "OfertasDisciplinas",
            columns: table => new
            {
                DisciplinaId = table.Column<Guid>(type: "TEXT", nullable: false),
                TurmaId = table.Column<Guid>(type: "TEXT", nullable: false),
                ProfessorTitularId = table.Column<Guid>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OfertasDisciplinas", x => new { x.TurmaId, x.DisciplinaId });
                table.ForeignKey(
                    name: "FK_OfertasDisciplinas_Disciplinas_DisciplinaId",
                    column: x => x.DisciplinaId,
                    principalTable: "Disciplinas",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_OfertasDisciplinas_Turmas_TurmaId",
                    column: x => x.TurmaId,
                    principalTable: "Turmas",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_OfertasDisciplinas_DisciplinaId",
            table: "OfertasDisciplinas",
            column: "DisciplinaId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "OfertasDisciplinas");
    }
}
