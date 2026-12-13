using GestaoEscolar.Aplicacao.Usuarios;
using GestaoEscolar.Dominio.Excecoes;
using GestaoEscolar.Dominio.Usuarios.Enums;

namespace GestaoEscolar.Aplicacao.Turmas;

public sealed class AtribuirProfessorTitular(IRepositorioOfertasDisciplinas ofertas, IRepositorioUsuarios usuarios)
{
    public async Task ExecutarAsync(AtribuicaoDeTitular atribuicao, CancellationToken cancellationToken)
    {
        var oferta = await ofertas.ObterAsync(atribuicao.Oferta, cancellationToken)
            ?? throw new RecursoNaoEncontradoException("Oferta de disciplina não encontrada.");

        var usuario = await usuarios.ObterPorIdAsync(
            atribuicao.ProfessorId, cancellationToken)
            ?? throw new RecursoNaoEncontradoException("Usuário não encontrado.");

        if (!usuario.PossuiPerfil(PerfilUsuario.Professor))
            throw new UsuarioSemPerfilProfessorException();

        oferta.AtribuirProfessorTitular(usuario.Id);
        await ofertas.SalvarAlteracoesAsync(cancellationToken);
    }
}