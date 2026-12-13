using GestaoEscolar.Dominio.Avaliacoes.CalculoMedia;
using GestaoEscolar.Dominio.Boletins;
using GestaoEscolar.Dominio.Disciplinas;
using GestaoEscolar.Dominio.Excecoes;
using GestaoEscolar.Dominio.Turmas;

namespace GestaoEscolar.Aplicacao.Boletins;

public sealed class PrepararBoletim(IConsultaGradeAluno consultaGradeAluno, SeletorRegraCalculoMedia seletor)
{
    public async Task<IReadOnlyList<ResultadoDisciplina>> ExecutarAsync(
        Boletim boletim)
    {
        ArgumentNullException.ThrowIfNull(boletim);

        var ofertas = await consultaGradeAluno.BuscaPorAlunoEAnoAsync(boletim.AlunoId, boletim.AnoLetivo);

        if (ofertas.Count == 0)
            throw new ConflitoNegocioException("A turma não possui disciplinas para preparar o boletim.");

        var resultados = ofertas.Select(item => PrepararResultado(boletim, item)).ToArray();
        return Array.AsReadOnly(resultados);
    }

    private ResultadoDisciplina PrepararResultado(Boletim boletim, (OfertaDisciplina Oferta, Disciplina Disciplina) item)
    {
        var (oferta, disciplina) = item;

        if (oferta.DisciplinaId != disciplina.Id)
            throw new ArgumentException("A disciplina informada não corresponde à oferta.", nameof(item));

        var notas = oferta.ObterNotaDoBimestre(boletim.AlunoId, boletim.Bimestre)
            ?? throw new ConflitoNegocioException($"Existem notas pendentes em {disciplina.Nome}.");

        var regra = seletor.Obter(disciplina.ModalidadeMedia);
        var media = disciplina.CalcularMedia(notas, regra);

        return new ResultadoDisciplina(disciplina.Id, media);
    }
}