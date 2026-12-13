using GestaoEscolar.Aplicacao.Turmas;
using GestaoEscolar.Dominio.Turmas;
using GestaoEscolar.Infraestrutura.Context;
using Microsoft.EntityFrameworkCore;

namespace GestaoEscolar.Infraestrutura.Turmas;

public sealed class RepositorioMatriculas(GestaoEscolarDbContext context) : IRepositorioMatriculas
{
    public async Task AdicionarAsync(Matricula matricula, CancellationToken cancellationToken)
    {
        context.Matriculas.Add(matricula);
        await context.SaveChangesAsync(cancellationToken);
    }

    public Task<bool> ExisteAsync(Matricula matricula, CancellationToken cancellationToken)
    {
        return context.Matriculas.AnyAsync(registro => registro.AlunoId == matricula.AlunoId && registro.TurmaId == matricula.TurmaId, cancellationToken);
    }

    public Task<bool> TurmaExisteAsync(Guid turmaId, CancellationToken cancellationToken)
    {
        return context.Turmas.AnyAsync(turma => turma.Id == turmaId, cancellationToken);
    }

    public Task<bool> PossuiMatriculaNoAnoAsync(Matricula matricula, CancellationToken cancellationToken)
    {
        var anoLetivo = context.Turmas.Where(turma => turma.Id == matricula.TurmaId).Select(turma => turma.AnoLetivo);

        return context.Matriculas
            .Where(registro => registro.AlunoId == matricula.AlunoId)
            .Join(
                context.Turmas,
                registro => registro.TurmaId,
                turma => turma.Id,
                (registro, turma) => turma)
            .AnyAsync(
                turma => anoLetivo.Contains(turma.AnoLetivo),
                cancellationToken);
    }
}