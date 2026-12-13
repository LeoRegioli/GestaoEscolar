namespace GestaoEscolar.Dominio.Excecoes;

public class ConflitoNegocioException(string mensagem) : Exception(mensagem) { }