using GestaoEscolar.Aplicacao.Usuarios;
using GestaoEscolar.Dominio.Usuarios;
using GestaoEscolar.Infraestrutura.Context;
using Microsoft.EntityFrameworkCore;

namespace GestaoEscolar.Infraestrutura.Usuarios;

public class RepositorioUsuarios(GestaoEscolarDbContext context) : IRepositorioUsuarios
{
    public async Task<IReadOnlyList<Usuario>> ListarAsync(CancellationToken cancellationToken)
    {
        var usuarios = await context.Usuarios.AsNoTracking().OrderBy(u => u.Nome).ThenBy(u => u.Id).ToListAsync(cancellationToken);
        return usuarios;
    }
       
    public async Task AdicionarAsync(Usuario usuario, CancellationToken cancellationToken)
    {
        context.Usuarios.Add(usuario);
        await context.SaveChangesAsync(cancellationToken);
    }

    public Task<Usuario?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var usuario = context.Usuarios.AsNoTracking().SingleOrDefaultAsync(u => u.Id == id, cancellationToken);
        return usuario;
    }
}
