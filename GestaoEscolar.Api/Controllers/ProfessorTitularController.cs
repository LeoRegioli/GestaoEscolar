using GestaoEscolar.Api.Contratos.Turmas;
using GestaoEscolar.Aplicacao.Turmas;
using GestaoEscolar.Dominio.Turmas;
using Microsoft.AspNetCore.Mvc;

namespace GestaoEscolar.Api.Controllers;

[ApiController]
[Route("api/turmas/{turmaId:guid}/ofertas/{disciplinaId:guid}/professor-titular")]
public sealed class ProfessorTitularController(
    AtribuirProfessorTitular atribuirProfessorTitular) : ControllerBase
{
    [HttpPut]
    public async Task<IActionResult> Definir(
        [FromRoute] OfertaRoute rota,
        [FromBody] AtribuirProfessorTitularRequest request)
    {
        if (request.ProfessorId == Guid.Empty)
            return BadRequest("Informe o ID do professor.");

        var oferta = new ChaveOferta(rota.TurmaId, rota.DisciplinaId);
        var atribuicao = new AtribuicaoDeTitular(oferta, request.ProfessorId);
        await atribuirProfessorTitular.ExecutarAsync(atribuicao, HttpContext.RequestAborted);

        return NoContent();
    }
}