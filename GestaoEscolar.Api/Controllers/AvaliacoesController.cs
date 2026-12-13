using GestaoEscolar.Api.Contratos.Avaliacoes;
using GestaoEscolar.Api.Contratos.Turmas;
using GestaoEscolar.Aplicacao.Turmas;
using GestaoEscolar.Dominio.Avaliacoes;
using GestaoEscolar.Dominio.Turmas;
using Microsoft.AspNetCore.Mvc;

namespace GestaoEscolar.Api.Controllers;

[ApiController]
[Route("api/turmas/{turmaId:guid}/ofertas/{disciplinaId:guid}/avaliacoes")]
public sealed class AvaliacoesController(CriarAvaliacaoDaOferta criarAvaliacao)
    : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Criar([FromRoute] OfertaRoute rota, [FromBody] CriarAvaliacaoRequest request)
    {
        var oferta = new ChaveOferta(rota.TurmaId, rota.DisciplinaId);
        var definicao = new DefinicaoAvaliacao
        {
            Titulo = request.Titulo.Trim(),
            Categoria = request.Categoria!.Value,
            Bimestre = request.Bimestre!.Value
        };
        var pedido = new NovaAvaliacaoDaOferta(oferta, definicao);
        var avaliacao = await criarAvaliacao.ExecutarAsync(pedido, HttpContext.RequestAborted);
        return StatusCode(StatusCodes.Status201Created, avaliacao);
    }
}