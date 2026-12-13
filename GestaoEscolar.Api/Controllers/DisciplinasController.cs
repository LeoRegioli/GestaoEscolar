using GestaoEscolar.Api.Contratos.Disciplinas;
using GestaoEscolar.Aplicacao.Disciplinas;
using GestaoEscolar.Dominio.Disciplinas;
using Microsoft.AspNetCore.Mvc;

namespace GestaoEscolar.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DisciplinasController(CadastrarDisciplina cadastrarDisciplina, IRepositorioDisciplinas repositorio) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<Disciplina>> Criar(CriarDisciplinaRequest request, CancellationToken cancellationToken)
    {
        var cadastro = new CadastroDeDisciplina(request.Nome, request.Modalidade!.Value);
        var disciplina = await cadastrarDisciplina.ExecutarAsync(cadastro, cancellationToken);

        return CreatedAtAction(nameof(ObterPorId), new { id = disciplina.Id }, disciplina);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Disciplina>> ObterPorId(Guid id, CancellationToken cancellation)
    {
        var disciplina = await repositorio.ObterPorIdAsync(id, cancellation);
        return (disciplina is null) ? NotFound() : Ok(disciplina);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Disciplina>>> Listar(CancellationToken cancellation)
    {
        var listaDisciplinas = await repositorio.ListarAsync(cancellation);
        return Ok(listaDisciplinas);
    }
}
