using GestaoEscolar.Aplicacao.Disciplinas;
using GestaoEscolar.Dominio.Disciplinas;
using GestaoEscolar.Infraestrutura.Context;
using Microsoft.EntityFrameworkCore;

namespace GestaoEscolar.Infraestrutura.Disciplinas;

public class RepositorioDisciplinas(GestaoEscolarDbContext context) : IRepositorioDisciplinas
{
    public async Task AdicionarAsync(Disciplina disciplina, CancellationToken cancellationToken)
    {
        context.Disciplinas.Add(disciplina);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Disciplina>> ListarAsync(CancellationToken cancellationToken)
    {
        var listaDisciplinas = await context.Disciplinas.AsNoTracking().OrderBy(x => x.Nome).ToListAsync(cancellationToken);
        return listaDisciplinas;
    }

    public Task<Disciplina?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var disciplina = context.Disciplinas.AsNoTracking().SingleOrDefaultAsync(d => d.Id == id, cancellationToken);
        return disciplina;
    }
}
