using GestaoEscolar.Dominio.Avaliacoes;

namespace GestaoEscolar.Aplicacao.Avaliacoes;

public sealed class DadosLancamentoNota
{
    public required Guid AvaliacaoId { get; init; }
    public required Guid AlunoId { get; init; }
    public required Nota Nota { get; init; }
}