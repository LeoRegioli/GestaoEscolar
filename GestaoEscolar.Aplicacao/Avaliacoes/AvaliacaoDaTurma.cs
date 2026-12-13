using GestaoEscolar.Dominio.Avaliacoes;

namespace GestaoEscolar.Aplicacao.Avaliacoes;

public sealed record AvaliacaoDaTurma(Avaliacao Avaliacao, Guid TurmaId);