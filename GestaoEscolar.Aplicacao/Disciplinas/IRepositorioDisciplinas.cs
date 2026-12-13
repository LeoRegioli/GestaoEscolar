using GestaoEscolar.Dominio.Disciplinas;

namespace GestaoEscolar.Aplicacao.Disciplinas;

public interface IRepositorioDisciplinas
{
    Task AdicionarAsync(Disciplina disciplina, CancellationToken cancellationToken);
    Task<Disciplina?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Disciplina>> ListarAsync(CancellationToken cancellationToken);
}
