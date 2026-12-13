using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestaoEscolar.Infraestrutura.Migrations;

/// <inheritdoc />
public partial class _20261213014327_AdicionarMatriculas : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "LancamentosDeNota",
            columns: table => new
            {
                AlunoId = table.Column<Guid>(type: "TEXT", nullable: false),
                AvaliacaoId = table.Column<Guid>(type: "TEXT", nullable: false),
                Valor = table.Column<decimal>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_LancamentosDeNota", x => new { x.AvaliacaoId, x.AlunoId });
                table.ForeignKey(
                    name: "FK_LancamentosDeNota_Avaliacoes_AvaliacaoId",
                    column: x => x.AvaliacaoId,
                    principalTable: "Avaliacoes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_LancamentosDeNota_Usuarios_AlunoId",
                    column: x => x.AlunoId,
                    principalTable: "Usuarios",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Matriculas",
            columns: table => new
            {
                AlunoId = table.Column<Guid>(type: "TEXT", nullable: false),
                TurmaId = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Matriculas", x => new { x.AlunoId, x.TurmaId });
                table.ForeignKey(
                    name: "FK_Matriculas_Turmas_TurmaId",
                    column: x => x.TurmaId,
                    principalTable: "Turmas",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Matriculas_Usuarios_AlunoId",
                    column: x => x.AlunoId,
                    principalTable: "Usuarios",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_LancamentosDeNota_AlunoId",
            table: "LancamentosDeNota",
            column: "AlunoId");

        migrationBuilder.CreateIndex(
            name: "IX_Matriculas_TurmaId",
            table: "Matriculas",
            column: "TurmaId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "LancamentosDeNota");

        migrationBuilder.DropTable(
            name: "Matriculas");
    }
}
