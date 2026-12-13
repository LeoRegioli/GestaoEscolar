using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestaoEscolar.Infraestrutura.Migrations;

/// <inheritdoc />
public partial class _20261212204509_VincularProfessorTitularAoUsuario : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateIndex(
            name: "IX_OfertasDisciplinas_ProfessorTitularId",
            table: "OfertasDisciplinas",
            column: "ProfessorTitularId");

        migrationBuilder.AddForeignKey(
            name: "FK_OfertasDisciplinas_Usuarios_ProfessorTitularId",
            table: "OfertasDisciplinas",
            column: "ProfessorTitularId",
            principalTable: "Usuarios",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_OfertasDisciplinas_Usuarios_ProfessorTitularId",
            table: "OfertasDisciplinas");

        migrationBuilder.DropIndex(
            name: "IX_OfertasDisciplinas_ProfessorTitularId",
            table: "OfertasDisciplinas");
    }
}
