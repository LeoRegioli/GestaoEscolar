using System.ComponentModel.DataAnnotations;
using GestaoEscolar.Dominio.Usuarios.Enums;

namespace GestaoEscolar.Api.Contratos.Usuarios;

public sealed class CriarUsuarioRequest
{
    [Required]
    public string Nome { get; init; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; init; } = string.Empty;

    [Required, EnumDataType(typeof(PerfilUsuario))]
    public PerfilUsuario? PerfilInicial { get; init; }

    [EnumDataType(typeof(PerfilUsuario))]
    public PerfilUsuario? SegundoPerfil { get; init; }
}