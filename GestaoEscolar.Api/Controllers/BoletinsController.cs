using GestaoEscolar.Aplicacao.Boletins;
using GestaoEscolar.Aplicacao.Boletins.Exportacao;
using GestaoEscolar.Dominio.Boletins;
using Microsoft.AspNetCore.Mvc;

namespace GestaoEscolar.Api.Controllers;

[ApiController]
[Route("api/boletins")]
public sealed class BoletinsController(IRepositorioBoletins repositorio,ExportarBoletim exportarBoletim) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<Boletim>> Obter([FromQuery] ChaveBoletim chave,CancellationToken cancellationToken)
    {
        var boletim = await repositorio.ObterAsync(chave, cancellationToken);

        if (boletim is null)
            return NotFound();

        return Ok(boletim);
    }

    [HttpGet("csv")]
    public async Task<IActionResult> ExportarCsv([FromQuery] ChaveBoletim chave,[FromKeyedServices("csv")] IConstrutorBoletim construtor)
    {
        var arquivo = await GerarArquivo(chave, construtor);

        if (arquivo is null)
            return NotFound();

        return File(arquivo, "text/csv", "boletim.csv");
    }

    [HttpGet("pdf")]
    public async Task<IActionResult> ExportarPdf([FromQuery] ChaveBoletim chave,[FromKeyedServices("pdf")] IConstrutorBoletim construtor)
    {
        var arquivo = await GerarArquivo(chave, construtor);
        if (arquivo is null)
            return NotFound();

        return File(arquivo, "application/pdf", "boletim.pdf");
    }

    private async Task<byte[]?> GerarArquivo(ChaveBoletim chave,IConstrutorBoletim construtor)
    {
        var boletim = await repositorio.ObterAsync(chave, HttpContext.RequestAborted);

        if (boletim is null)
            return null;

        return exportarBoletim.Executar(boletim, construtor);
    }
}