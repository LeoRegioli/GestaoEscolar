using GestaoEscolar.Aplicacao.Boletins;
using GestaoEscolar.Dominio.Boletins;
using GestaoEscolar.Infraestrutura.Context;
using Microsoft.EntityFrameworkCore;

namespace GestaoEscolar.Infraestrutura.Boletins;

public sealed class RepositorioBoletins(GestaoEscolarDbContext context) : IRepositorioBoletins
{
    public Task<Boletim?> ObterAsync(ChaveBoletim chave, CancellationToken cancellationToken)
    {
        return context.Boletins.SingleOrDefaultAsync(
            b => b.AlunoId == chave.AlunoId
              && b.AnoLetivo == chave.AnoLetivo
              && b.Bimestre == chave.Bimestre,
            cancellationToken
        );
    }

    public async Task SalvarAsync(Boletim boletim, CancellationToken cancellationToken)
    {
        if (context.Entry(boletim).State == EntityState.Detached)
            context.Boletins.Add(boletim);

        await context.SaveChangesAsync(cancellationToken);
    }
}