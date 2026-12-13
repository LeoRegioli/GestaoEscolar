using GestaoEscolar.Dominio.Boletins;

namespace GestaoEscolar.Aplicacao.Boletins;

public interface IRepositorioBoletins
{
    Task<Boletim?> ObterAsync(ChaveBoletim chave,CancellationToken cancellationToken);
    Task SalvarAsync(Boletim boletim,CancellationToken cancellationToken);
}