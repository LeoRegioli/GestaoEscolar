using GestaoEscolar.Dominio.Disciplinas.Enums;

namespace GestaoEscolar.Dominio.Avaliacoes.CalculoMedia;

public sealed class MediaPonderada : IRegraCalculoMedia
{
    public ModalidadeMedia Modalidade => ModalidadeMedia.Ponderada;

    public decimal Calcular(NotasDoBimestre notas)
    {
        ArgumentNullException.ThrowIfNull(notas);

        const decimal pesoProvas = 0.70m;
        const decimal pesoTrabalhos = 0.30m;

        var mediaProvas = notas.Provas.Average(nota => nota.Valor);
        var mediaTrabalhos = notas.Trabalhos.Average(nota => nota.Valor);

        return mediaProvas * pesoProvas + mediaTrabalhos * pesoTrabalhos;
    }
}