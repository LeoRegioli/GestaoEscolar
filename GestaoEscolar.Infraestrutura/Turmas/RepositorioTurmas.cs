using GestaoEscolar.Aplicacao.Turmas;
using GestaoEscolar.Dominio.Turmas;
using GestaoEscolar.Infraestrutura.Context;
using Microsoft.EntityFrameworkCore;

namespace GestaoEscolar.Infraestrutura.Turmas;

public class RepositorioTurmas(GestaoEscolarDbContext context) : IRepositorioTurmas
{
    public async Task AdicionarAsync(Turma turma, CancellationToken cancellationToken)
    {
        context.Turmas.Add(turma);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Turma>> ListarAsync(CancellationToken cancellationToken)
    {
        var listarTurmas = await context.Turmas.AsNoTracking().OrderBy(x => x.Nome).ToListAsync(cancellationToken);
        return listarTurmas;
    }

    public Task<Turma?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var turma = context.Turmas.AsNoTracking().SingleOrDefaultAsync(turma => turma.Id == id, cancellationToken);
        return turma;
    }
}
