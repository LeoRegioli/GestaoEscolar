using GestaoEscolar.Aplicacao.Avaliacoes;
using GestaoEscolar.Dominio.Avaliacoes;
using GestaoEscolar.Infraestrutura.Context;
using Microsoft.EntityFrameworkCore;

namespace GestaoEscolar.Infraestrutura.Avaliacoes;

public sealed class RepositorioAvaliacoes(GestaoEscolarDbContext context) : IRepositorioAvaliacoes
{
    public Task<AvaliacaoDaTurma?> ObterAsync(Guid avaliacaoId,CancellationToken cancellationToken)
    {
        return context.Set<Avaliacao>().Where(avaliacao => avaliacao.Id == avaliacaoId)
            .Select(avaliacao => new AvaliacaoDaTurma(avaliacao, EF.Property<Guid>(avaliacao, "TurmaId"))).SingleOrDefaultAsync(cancellationToken);
    }

    public async Task SalvarAlteracoesAsync(CancellationToken cancellationToken)
    {
        await context.SaveChangesAsync(cancellationToken);
    }
}