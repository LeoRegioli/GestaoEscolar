using System.ComponentModel.DataAnnotations;

namespace GestaoEscolar.Api.Contratos.Avaliacoes;

public sealed record LancamentoNotaRequest(
    Guid AlunoId, [Required, Range(0, 10)] decimal? Valor
);