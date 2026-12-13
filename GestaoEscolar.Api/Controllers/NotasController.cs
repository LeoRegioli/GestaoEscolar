using GestaoEscolar.Api.Contratos.Avaliacoes;
using GestaoEscolar.Aplicacao.Avaliacoes;
using GestaoEscolar.Dominio.Avaliacoes;
using Microsoft.AspNetCore.Mvc;

namespace GestaoEscolar.Api.Controllers;

[ApiController]
[Route("api/avaliacoes/{avaliacaoId:guid}/notas")]
public sealed class NotasController(GerenciarNotas gerenciarNotas) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Lancar(Guid avaliacaoId,LancamentoNotaRequest request)
    {
        var dados = CriarDados(avaliacaoId, request);
        await gerenciarNotas.LancarAsync(dados, HttpContext.RequestAborted);

        return NoContent();
    }

    [HttpPut]
    public async Task<IActionResult> Corrigir(Guid avaliacaoId,LancamentoNotaRequest request)
    {
        var dados = CriarDados(avaliacaoId, request);
        await gerenciarNotas.CorrigirAsync(dados, HttpContext.RequestAborted);

        return NoContent();
    }

    private static DadosLancamentoNota CriarDados(Guid avaliacaoId,LancamentoNotaRequest request)
    {
        return new DadosLancamentoNota
        {
            AvaliacaoId = avaliacaoId,
            AlunoId = request.AlunoId,
            Nota = new Nota(request.Valor!.Value)
        };
    }
}