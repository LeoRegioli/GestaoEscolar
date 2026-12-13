using GestaoEscolar.Aplicacao.Boletins;
using GestaoEscolar.Dominio.Disciplinas;
using GestaoEscolar.Dominio.Excecoes;
using GestaoEscolar.Dominio.Turmas;
using GestaoEscolar.Infraestrutura.Context;
using Microsoft.EntityFrameworkCore;

namespace GestaoEscolar.Infraestrutura.Boletins;

public sealed class ConsultaGradeAluno(GestaoEscolarDbContext context) : IConsultaGradeAluno
{
    public async Task<IReadOnlyList<(OfertaDisciplina Oferta, Disciplina Disciplina)>>BuscaPorAlunoEAnoAsync(Guid alunoId, int anoLetivo)
    {
        var turmaId = await ObterTurmaAsync(alunoId, anoLetivo);
        return await ObterDisciplinasAsync(turmaId);
    }

    private async Task<Guid> ObterTurmaAsync(Guid alunoId, int anoLetivo)
    {
        var turmas = await context.Matriculas
            .Where(matricula => matricula.AlunoId == alunoId)
            .Join(
                context.Turmas,
                matricula => matricula.TurmaId,
                turma => turma.Id,
                (matricula, turma) => turma)
            .Where(turma => turma.AnoLetivo == anoLetivo)
            .Select(turma => turma.Id)
            .Take(2)
            .ToListAsync();

        return turmas.Count switch
        {
            0 => throw new RecursoNaoEncontradoException("Aluno sem matrícula neste ano letivo."),
            1 => turmas[0],
            _ => throw new ConflitoNegocioException("O aluno possui mais de uma turma neste ano letivo.")
        };
    }

    private async Task<IReadOnlyList<(OfertaDisciplina Oferta, Disciplina Disciplina)>>ObterDisciplinasAsync(Guid turmaId)
    {
        var ofertas = await context.OfertasDisciplinas.AsNoTracking().Include("_avaliacoes").Where(oferta => oferta.TurmaId == turmaId).ToListAsync();
        var disciplinaIds = ofertas.Select(oferta => oferta.DisciplinaId).ToArray();

        var disciplinas = await context.Disciplinas.AsNoTracking().Where(disciplina => disciplinaIds.Contains(disciplina.Id)).ToDictionaryAsync(disciplina => disciplina.Id);

        return ofertas.Select(oferta => (oferta, disciplinas[oferta.DisciplinaId])).ToArray();
    }
}