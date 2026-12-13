using GestaoEscolar.Dominio.Excecoes;

namespace GestaoEscolar.Dominio.Avaliacoes;

public sealed class ConflitoAvaliacaoException(string mensagem): ConflitoNegocioException(mensagem) { }