using GestaoEscolar.Api.Contratos.Turmas;
using GestaoEscolar.Aplicacao.Turmas;
using GestaoEscolar.Dominio.Turmas;
using Microsoft.AspNetCore.Mvc;

namespace GestaoEscolar.Api.Controllers;

[ApiController]
[Route("api/turmas/{turmaId:guid}/ofertas")]
public sealed class OfertasController(
    OfertarDisciplina ofertarDisciplina,
    IRepositorioOfertasDisciplinas repositorio) : ControllerBase
{
    [HttpGet("{disciplinaId:guid}")]
    public async Task<ActionResult<OfertaDisciplina>> ObterOferta([FromRoute] OfertaRoute rota, CancellationToken cancellationToken)
    {
        var chave = new ChaveOferta(rota.TurmaId, rota.DisciplinaId);
        var oferta = await repositorio.ObterAsync(chave, cancellationToken);

        if (oferta is null)
            return NotFound();

        return Ok(oferta);
    }

    [HttpPost]
    public async Task<ActionResult<OfertaDisciplina>> Criar(
        [FromRoute] Guid turmaId,
        [FromBody] CriarOfertaDisciplinaRequest request)
    {
        var chave = new ChaveOferta(turmaId, request.DisciplinaId);
        var oferta = await ofertarDisciplina.ExecutarAsync(chave, HttpContext.RequestAborted);
        return CreatedAtAction(nameof(ObterOferta), new { turmaId = oferta.TurmaId, disciplinaId = oferta.DisciplinaId }, oferta);
    }
}