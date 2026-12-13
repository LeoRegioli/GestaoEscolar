using GestaoEscolar.Dominio.Usuarios;
using GestaoEscolar.Dominio.Usuarios.Enums;

namespace GestaoEscolar.Api.Contratos.Usuarios;

public sealed class UsuarioResponse
{
    public required Guid Id { get; init; }
    public required string Nome { get; init; }
    public required string Email { get; init; }
    public required IReadOnlyList<PerfilUsuario> Perfis { get; init; }

    public static UsuarioResponse De(Usuario usuario)
    {
        var perfis = Enum.GetValues<PerfilUsuario>().Where(usuario.PossuiPerfil).ToArray();

        return new UsuarioResponse
        {
            Id = usuario.Id,
            Nome = usuario.Nome,
            Email = usuario.Email,
            Perfis = perfis
        };
    }
}