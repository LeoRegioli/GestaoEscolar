using GestaoEscolar.Dominio.Disciplinas.Enums;

namespace GestaoEscolar.Dominio.Avaliacoes.CalculoMedia;

public interface IRegraCalculoMedia
{
    ModalidadeMedia Modalidade { get; }
    decimal Calcular(NotasDoBimestre notas);
}