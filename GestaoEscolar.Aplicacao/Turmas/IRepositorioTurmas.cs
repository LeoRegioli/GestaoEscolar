using GestaoEscolar.Dominio.Turmas;

namespace GestaoEscolar.Aplicacao.Turmas;

public interface IRepositorioTurmas
{
    Task AdicionarAsync(Turma turma, CancellationToken cancellationToken);
    Task<Turma?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Turma>> ListarAsync(CancellationToken cancellationToken);
}
