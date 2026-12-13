using GestaoEscolar.Dominio.Excecoes;
using GestaoEscolar.Dominio.Usuarios.Enums;

namespace GestaoEscolar.Dominio.Usuarios;

public class Usuario
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Nome { get; }
    public string Email { get; }
    private readonly List<UsuarioPerfil> _perfis = [];

    private Usuario(string nome, string email)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nome);
        ArgumentException.ThrowIfNullOrWhiteSpace(email);

        Nome = nome.Trim();
        Email = email.Trim();
    }

    public Usuario(DadosPessoais dadosPessoais, PerfilUsuario perfilInicial) : this(dadosPessoais.Nome, dadosPessoais.Email)
    {
        AdicionarPerfil(perfilInicial);
    }

    public bool PossuiPerfil(PerfilUsuario perfil) => _perfis.Any(atribuicao => atribuicao.Perfil == perfil);

    public void AdicionarPerfil(PerfilUsuario perfil)
    {
        if (!Enum.IsDefined(perfil))
            throw new ArgumentOutOfRangeException(nameof(perfil), perfil, "Perfil inválido.");

        if (PossuiPerfil(perfil))
            return;

        if (!PodeAdicionarPerfil(perfil))
            throw new ValidacaoNegocioException("Apenas perfis Professor e Secretaria podem ser combinados.");

        _perfis.Add(new UsuarioPerfil(perfil));
    }

    private bool PodeAdicionarPerfil(PerfilUsuario perfil)
    {
        if (_perfis.Count == 0)
            return true;

        return perfil switch
        {
            PerfilUsuario.Professor => PossuiPerfil(PerfilUsuario.Secretaria),
            PerfilUsuario.Secretaria => PossuiPerfil(PerfilUsuario.Professor),
            _ => false
        };
    }
}
