using GestaoEscolar.Api.Contratos.Turmas;
using GestaoEscolar.Aplicacao.Turmas;
using GestaoEscolar.Dominio.Turmas;
using Microsoft.AspNetCore.Mvc;

namespace GestaoEscolar.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class TurmasController(CadastrarTurma cadastrarTurma, IRepositorioTurmas repositorio) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<Turma>> Criar(CriarTurmaRequest request, CancellationToken cancellationToken)
    {
        var cadastro = new CadastroDeTurma(request.Nome, request.AnoLetivo);

        var turma = await cadastrarTurma.ExecutarAsync(cadastro, cancellationToken);
        return CreatedAtAction(nameof(ObterPorId), new { id = turma.Id }, turma);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Turma>> ObterPorId(Guid id, CancellationToken cancellationToken)
    {
        var turma = await repositorio.ObterPorIdAsync(id, cancellationToken);

        if (turma is null)
            return NotFound();

        return Ok(turma);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Turma>>> Listar(CancellationToken cancellationToken)
    {
        var turmas = await repositorio.ListarAsync(cancellationToken);
        return Ok(turmas);
    }
}