using GestaoEscolar.Aplicacao.Turmas;
using GestaoEscolar.Dominio.Turmas;
using Microsoft.AspNetCore.Mvc;

namespace GestaoEscolar.Api.Controllers;

[ApiController]
[Route("api/turmas/{turmaId:guid}/matriculas")]
public sealed class MatriculasController(
    MatricularAluno matricularAluno) : ControllerBase
{
    [HttpPost("{alunoId:guid}")]
    public async Task<IActionResult> Matricular(Guid turmaId, Guid alunoId)
    {
        if (turmaId == Guid.Empty || alunoId == Guid.Empty)
            return BadRequest("Informe a turma e o aluno.");

        var matricula = new Matricula(alunoId, turmaId);
        await matricularAluno.ExecutarAsync(matricula, HttpContext.RequestAborted);
        return StatusCode(StatusCodes.Status201Created, matricula);
    }
}