using GestaoEscolar.Dominio.Avaliacoes.Enums;

namespace GestaoEscolar.Aplicacao.Boletins;

public sealed record ChaveBoletim
{
    public required Guid AlunoId { get; init; }
    public required int AnoLetivo { get; init; }
    public required Bimestre Bimestre { get; init; }
}