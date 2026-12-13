using GestaoEscolar.Dominio.Avaliacoes;
using GestaoEscolar.Dominio.Avaliacoes.Enums;

namespace GestaoEscolar.Dominio.Turmas;

public sealed class OfertaDisciplina(Guid turmaId, Guid disciplinaId)
{
    public Guid DisciplinaId { get; } = (disciplinaId != Guid.Empty) ? disciplinaId : throw new ArgumentException("Informe a disciplina da oferta", nameof(disciplinaId));
    public Guid TurmaId { get; } = (turmaId != Guid.Empty) ? turmaId : throw new ArgumentException("Informe a turma da oferta", nameof(turmaId));
    public Guid? ProfessorTitularId { get; private set; }
    private readonly List<Avaliacao> _avaliacoes = [];

    public Avaliacao CriarAvaliacao(DefinicaoAvaliacao definicao)
    {
        ArgumentNullException.ThrowIfNull(definicao);

        if (ProfessorTitularId is null)
            throw new ConflitoAvaliacaoException("Atribua um professor titular antes de criar uma avaliação.");

        var quantidadeAvaliacoes = _avaliacoes.Count(x => x.Definicao.Bimestre == definicao.Bimestre && x.Definicao.Categoria == definicao.Categoria);
        if (quantidadeAvaliacoes >= 2)
            throw new ConflitoAvaliacaoException("Já existem duas avaliações cadastradas para esta categoria neste bimestre.");

        var avaliacao = new Avaliacao(Guid.NewGuid(), definicao);
        _avaliacoes.Add(avaliacao);
        return avaliacao;
    }

    public void AtribuirProfessorTitular(Guid professorId)
    {
        ProfessorTitularId = (professorId != Guid.Empty) ? professorId : throw new ArgumentException("Informe o professor Titular da oferta", nameof(professorId));
    }

    public NotasDoBimestre? ObterNotaDoBimestre(Guid alunoId, Bimestre bimestre)
    {
        var avaliacoes = _avaliacoes.Where(avaliacao => avaliacao.Definicao.Bimestre == bimestre).ToList();

        var provas = avaliacoes.Where(avaliacao =>avaliacao.Definicao.Categoria == CategoriaAvaliacao.Prova);

        var trabalhos = avaliacoes.Where(avaliacao =>avaliacao.Definicao.Categoria == CategoriaAvaliacao.Trabalho);

        var notasProvas = ObterNotas(provas, alunoId);
        var notasTrabalhos = ObterNotas(trabalhos, alunoId);

        if (notasProvas.Count != 2 || notasTrabalhos.Count != 2)
            return null;

        return new NotasDoBimestre(notasProvas, notasTrabalhos);
    }

    private static List<Nota> ObterNotas(IEnumerable<Avaliacao> avaliacoes, Guid alunoId)
    {
        return avaliacoes.Select(avaliacao => avaliacao.ObterNotaDoAluno(alunoId)).OfType<Nota>().ToList();
    }
}
