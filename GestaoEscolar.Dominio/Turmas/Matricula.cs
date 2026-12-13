namespace GestaoEscolar.Dominio.Turmas;

public sealed class Matricula(Guid alunoId, Guid turmaId)
{
    public Guid AlunoId { get; } = (alunoId != Guid.Empty) ? alunoId : throw new ArgumentException("Informe o aluno para realizar a matricula.", nameof(alunoId));
    public Guid TurmaId { get; } = (turmaId != Guid.Empty) ? turmaId : throw new ArgumentException("Informe a turma para realizar a matricula.", nameof(turmaId));

}
