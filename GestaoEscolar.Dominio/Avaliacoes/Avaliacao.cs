using GestaoEscolar.Dominio.Excecoes;

namespace GestaoEscolar.Dominio.Avaliacoes;

public class Avaliacao
{
    public Guid Id { get; private set; }
    public DefinicaoAvaliacao Definicao { get; private set; } = null!;
    private readonly List<LancamentoDeNota> LancamentoDeNotas = [];

    private Avaliacao() { }

    public Avaliacao(Guid id, DefinicaoAvaliacao definicao)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Informe o ID da avaliação.", nameof(id));

        ArgumentNullException.ThrowIfNull(definicao);

        Id = id;
        Definicao = definicao;
    }

    public void LancarNota(Guid alunoId, Nota nota)
    {
        var alunoJaTemNota = LancamentoDeNotas.Any(x => x.AlunoId == alunoId);
        if (alunoJaTemNota)
        {
            throw new ConflitoNegocioException("O aluno já tem uma nota lançada nesta avaliação.");
        }

        LancamentoDeNotas.Add(new LancamentoDeNota(alunoId, nota));
    }

    public void CorrigirNota(Guid alunoId, Nota novaNota)
    {
        var lancamento = LancamentoDeNotas.FirstOrDefault(x => x.AlunoId == alunoId) ??
            throw new ConflitoNegocioException("O aluno ainda não tem nota lançada nesta avaliação.");

        lancamento.CorrigirNota(novaNota);
    }

    public Nota? ObterNotaDoAluno(Guid alunoId)
    {
        var lancamento = LancamentoDeNotas.FirstOrDefault(l => l.AlunoId == alunoId);
        return lancamento?.Nota;
    }
}