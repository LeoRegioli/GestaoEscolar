using GestaoEscolar.Api.Contratos.Usuarios;
using GestaoEscolar.Aplicacao.Usuarios;
using Microsoft.AspNetCore.Mvc;

namespace GestaoEscolar.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UsuariosController(CadastrarUsuario cadastrarUsuario, IRepositorioUsuarios repositorio) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<UsuarioResponse>> Criar(CriarUsuarioRequest request, CancellationToken cancellationToken)
    {
        var cadastro = new CadastroDeUsuario
        {
            Nome = request.Nome,
            Email = request.Email,
            PerfilInicial = request.PerfilInicial!.Value,
            SegundoPerfil = request.SegundoPerfil
        };

        var usuario = await cadastrarUsuario.ExecutarAsync(cadastro, cancellationToken);
        return CreatedAtAction(nameof(ObterPorId), new { id = usuario.Id }, UsuarioResponse.De(usuario));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<UsuarioResponse>> ObterPorId(Guid id, CancellationToken cancellationToken)
    {
        var usuario = await repositorio.ObterPorIdAsync(id, cancellationToken);

        if (usuario is null)
            return NotFound();

        return Ok(UsuarioResponse.De(usuario));
    }
}
