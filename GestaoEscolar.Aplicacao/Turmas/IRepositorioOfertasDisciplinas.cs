using GestaoEscolar.Dominio.Turmas;

namespace GestaoEscolar.Aplicacao.Turmas;

public interface IRepositorioOfertasDisciplinas
{
    Task AdicionarAsync(OfertaDisciplina oferta, CancellationToken cancellationToken);
    Task<OfertaDisciplina?> ObterAsync(ChaveOferta chave, CancellationToken cancellationToken);
    Task SalvarAlteracoesAsync(CancellationToken cancellationToken);
    Task<bool> TurmaExisteAsync(Guid turmaId, CancellationToken cancellationToken);
    Task<bool> DisciplinaExisteAsync(Guid disciplinaId, CancellationToken cancellationToken);
}
