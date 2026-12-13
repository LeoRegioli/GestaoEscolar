using GestaoEscolar.Dominio.Turmas;

namespace GestaoEscolar.Aplicacao.Turmas;

public interface IRepositorioMatriculas
{
    Task AdicionarAsync(Matricula matricula, CancellationToken cancellationToken);
    Task<bool> ExisteAsync(Matricula matricula, CancellationToken cancellationToken);
    Task<bool> TurmaExisteAsync(Guid turmaId, CancellationToken cancellationToken);
    Task<bool> PossuiMatriculaNoAnoAsync(Matricula matricula, CancellationToken cancellationToken);
}