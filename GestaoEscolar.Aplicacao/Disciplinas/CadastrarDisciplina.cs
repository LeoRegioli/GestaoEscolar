using GestaoEscolar.Dominio.Disciplinas;

namespace GestaoEscolar.Aplicacao.Disciplinas;

public sealed class CadastrarDisciplina(IRepositorioDisciplinas repositorio)
{
    public async Task<Disciplina> ExecutarAsync(CadastroDeDisciplina cadastro, CancellationToken cancellationToken)
    {
        var disciplina = new Disciplina(cadastro.Nome, cadastro.Modalidade);
        await repositorio.AdicionarAsync(disciplina, cancellationToken);
        return disciplina;
    }
}