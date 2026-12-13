using GestaoEscolar.Dominio.Usuarios;

namespace GestaoEscolar.Aplicacao.Usuarios;

public interface IRepositorioUsuarios
{
    Task AdicionarAsync(Usuario usuario, CancellationToken cancellationToken);
    Task<Usuario?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken);
}
