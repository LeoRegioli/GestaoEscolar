using GestaoEscolar.Dominio.Disciplinas.Enums;

namespace GestaoEscolar.Dominio.Avaliacoes.CalculoMedia;

public sealed class MediaSimples : IRegraCalculoMedia
{
    public ModalidadeMedia Modalidade => ModalidadeMedia.Simples;

    public decimal Calcular(NotasDoBimestre notas)
    {
        ArgumentNullException.ThrowIfNull(notas);

        return notas.Provas
            .Concat(notas.Trabalhos)
            .Average(nota => nota.Valor);
    }
}