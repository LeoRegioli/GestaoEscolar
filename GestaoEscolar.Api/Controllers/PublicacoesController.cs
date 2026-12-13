using GestaoEscolar.Aplicacao.Boletins;
using Microsoft.AspNetCore.Mvc;

namespace GestaoEscolar.Api.Controllers;

[ApiController]
[Route("api/boletins/publicacoes")]
public sealed class PublicacoesController(PublicarBoletim publicarBoletim, NotificarPublicacao notificarPublicacao) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Publicar([FromBody] ChaveBoletim chave,CancellationToken cancellationToken)
    {
        var boletim = await publicarBoletim.ExecutarAsync(chave, cancellationToken);
        await notificarPublicacao.ExecutarAsync(boletim, cancellationToken);
        return Ok(boletim);
    }
}