namespace GestaoEscolar.Dominio.Excecoes;

public sealed class RecursoNaoEncontradoException(string mensagem) : Exception(mensagem) { }