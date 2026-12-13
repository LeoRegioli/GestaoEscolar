using GestaoEscolar.Dominio.Avaliacoes;

namespace GestaoEscolar.Aplicacao.Avaliacoes;

public interface IRepositorioAvaliacoes
{
    Task<AvaliacaoDaTurma?> ObterAsync(Guid avaliacaoId, CancellationToken cancellationToken);

    Task SalvarAlteracoesAsync(CancellationToken cancellationToken);
}