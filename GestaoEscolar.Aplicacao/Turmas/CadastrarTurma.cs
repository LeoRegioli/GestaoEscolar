using GestaoEscolar.Dominio.Turmas;

namespace GestaoEscolar.Aplicacao.Turmas;

public sealed class CadastrarTurma(IRepositorioTurmas repositorio)
{
    public async Task<Turma> ExecutarAsync(CadastroDeTurma cadastro,CancellationToken cancellationToken)
    {
        var turma = new Turma(cadastro.Nome, cadastro.AnoLetivo);
        await repositorio.AdicionarAsync(turma, cancellationToken);
        return turma;
    }
}