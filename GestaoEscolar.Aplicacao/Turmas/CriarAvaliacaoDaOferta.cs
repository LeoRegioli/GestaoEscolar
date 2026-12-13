using GestaoEscolar.Dominio.Avaliacoes;
using GestaoEscolar.Dominio.Excecoes;
using GestaoEscolar.Dominio.Turmas;

namespace GestaoEscolar.Aplicacao.Turmas;

public sealed record NovaAvaliacaoDaOferta(ChaveOferta Oferta, DefinicaoAvaliacao Definicao);

public sealed class CriarAvaliacaoDaOferta(IRepositorioOfertasDisciplinas ofertas)
{
    public async Task<Avaliacao> ExecutarAsync(NovaAvaliacaoDaOferta pedido, CancellationToken cancellationToken)
    {
        var oferta = await ofertas.ObterAsync(pedido.Oferta, cancellationToken) ?? throw new RecursoNaoEncontradoException("Oferta de disciplina não encontrada.");

        var avaliacao = oferta.CriarAvaliacao(pedido.Definicao);
        await ofertas.SalvarAlteracoesAsync(cancellationToken);
        return avaliacao;
    }
}