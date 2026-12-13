using GestaoEscolar.Dominio.Usuarios;
using GestaoEscolar.Dominio.Usuarios.Enums;

namespace GestaoEscolar.Aplicacao.Usuarios;

public class CadastrarUsuario(IRepositorioUsuarios repositorioUsuarios)
{
    public async Task<Usuario> ExecutarAsync(CadastroDeUsuario cadastro, CancellationToken cancellationToken)
    {
        var dadosPessoais = new DadosPessoais(cadastro.Nome, cadastro.Email);
        var usuario = new Usuario(dadosPessoais, cadastro.PerfilInicial);

        if (cadastro.SegundoPerfil is PerfilUsuario segundoPerfil)
            usuario.AdicionarPerfil(segundoPerfil);

        await repositorioUsuarios.AdicionarAsync(usuario, cancellationToken);
        return usuario;
    }
}
