using GestaoEscolar.Aplicacao.Turmas;
using GestaoEscolar.Dominio.Turmas;
using GestaoEscolar.Infraestrutura.Context;
using Microsoft.EntityFrameworkCore;

namespace GestaoEscolar.Infraestrutura.Turmas;

public class RepositorioOfertasDisciplinas(GestaoEscolarDbContext context) : IRepositorioOfertasDisciplinas
{
    public async Task AdicionarAsync(OfertaDisciplina oferta, CancellationToken cancellationToken)
    {
        context.OfertasDisciplinas.Add(oferta);
        await context.SaveChangesAsync(cancellationToken);
    }

    public Task<OfertaDisciplina?> ObterAsync(ChaveOferta chave, CancellationToken cancellationToken)
    {
        return context.OfertasDisciplinas.Include("_avaliacoes").SingleOrDefaultAsync(oferta => oferta.TurmaId == chave.TurmaId && oferta.DisciplinaId == chave.DisciplinaId, cancellationToken);
    }

    public async Task SalvarAlteracoesAsync(CancellationToken cancellationToken)
    {
        await context.SaveChangesAsync(cancellationToken);
    }

    public Task<bool> TurmaExisteAsync(Guid turmaId, CancellationToken cancellationToken)
    {
        return context.Turmas.AnyAsync(turma => turma.Id == turmaId, cancellationToken);
    }

    public Task<bool> DisciplinaExisteAsync(Guid disciplinaId, CancellationToken cancellationToken)
    {
        return context.Disciplinas.AnyAsync(disciplina => disciplina.Id == disciplinaId, cancellationToken);
    }
}
