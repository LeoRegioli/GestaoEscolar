using GestaoEscolar.Dominio.Avaliacoes.Enums;

namespace GestaoEscolar.Dominio.Boletins;

public class Boletim
{
    public required Guid AlunoId
    {
        get;
        init
        {
            if (value == Guid.Empty)
                throw new ArgumentException("Informe o aluno do boletim.", nameof(AlunoId));

            field = value;
        }
    }

    public required int AnoLetivo { get; set; }
    public required Bimestre Bimestre
    {
        get;
        init
        {
            if (!Enum.IsDefined(value))
                throw new ArgumentOutOfRangeException(nameof(Bimestre), value, "Bimestre inválido.");

            field = value;
        }
    }

    public DateTimeOffset? DataPublicacao { get; private set; }
    public IReadOnlyList<ResultadoDisciplina> ResultadosPublicados { get; private set; } = [];

    public void Publicar(IReadOnlyCollection<ResultadoDisciplina> resultados)
    {
        ArgumentNullException.ThrowIfNull(resultados);

        var copia = resultados.ToArray();
        if (copia.Length == 0)
            throw new ArgumentException("O boletim precisa ter pelo menos uma disciplina.", nameof(resultados));

        if (copia.Any(resultado => resultado is null))
            throw new ArgumentException("Uma disciplina está sem resultado.", nameof(resultados));

        var quantidadeDisciplinas = copia.Select(resultado => resultado.DisciplinaId).Distinct().Count();

        if (quantidadeDisciplinas != copia.Length)
            throw new ArgumentException("Uma disciplina aparece mais de uma vez no boletim.", nameof(resultados));

        ResultadosPublicados = Array.AsReadOnly(copia);
        DataPublicacao = DateTimeOffset.UtcNow;
    }
}