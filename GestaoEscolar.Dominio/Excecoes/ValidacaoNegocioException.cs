namespace GestaoEscolar.Dominio.Excecoes;

public class ValidacaoNegocioException(string mensagem) : Exception(mensagem) { }