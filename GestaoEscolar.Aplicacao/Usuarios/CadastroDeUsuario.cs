using GestaoEscolar.Dominio.Usuarios.Enums;

namespace GestaoEscolar.Aplicacao.Usuarios;

public sealed class CadastroDeUsuario
{
    public required string Nome { get; init; }
    public required string Email { get; init; }
    public required PerfilUsuario PerfilInicial { get; init; }
    public PerfilUsuario? SegundoPerfil { get; init; }
}