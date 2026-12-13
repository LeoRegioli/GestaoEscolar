using GestaoEscolar.Dominio.Disciplinas;
using GestaoEscolar.Dominio.Turmas;

namespace GestaoEscolar.Aplicacao.Boletins;

public interface IConsultaGradeAluno
{
    Task<IReadOnlyList<(OfertaDisciplina Oferta, Disciplina Disciplina)>> BuscaPorAlunoEAnoAsync(Guid alunoId, int anoLetivo);
}
