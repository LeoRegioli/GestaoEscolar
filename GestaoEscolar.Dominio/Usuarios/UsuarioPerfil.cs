using GestaoEscolar.Dominio.Usuarios.Enums;

namespace GestaoEscolar.Dominio.Usuarios;

public sealed class UsuarioPerfil
{
    public PerfilUsuario Perfil { get; private set; }

    internal UsuarioPerfil(PerfilUsuario perfil)
    {
        Perfil = perfil;
    }
}
