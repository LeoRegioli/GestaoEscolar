using GestaoEscolar.Dominio.Avaliacoes;
using GestaoEscolar.Dominio.Avaliacoes.CalculoMedia;
using GestaoEscolar.Dominio.Disciplinas.Enums;

namespace GestaoEscolar.Dominio.Disciplinas;

public class Disciplina(string nome, ModalidadeMedia modalidadeMedia)
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Nome { get; } = !string.IsNullOrWhiteSpace(nome) ? nome : throw new ArgumentException("Informe o nome da disciplina.", nameof(nome));
    public ModalidadeMedia ModalidadeMedia { get; } = Enum.IsDefined(modalidadeMedia) ? modalidadeMedia : throw new ArgumentOutOfRangeException(nameof(modalidadeMedia), modalidadeMedia, "Modalidade inválida.");

    public decimal CalcularMedia(NotasDoBimestre notas, IRegraCalculoMedia regra)
    {
        ArgumentNullException.ThrowIfNull(regra);

        if (regra.Modalidade != ModalidadeMedia)
            throw new ArgumentException("A regra informada não corresponde à disciplina.", nameof(regra));

        return regra.Calcular(notas);
    }
}