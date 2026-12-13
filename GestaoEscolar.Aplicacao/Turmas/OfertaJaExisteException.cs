using GestaoEscolar.Dominio.Excecoes;

namespace GestaoEscolar.Aplicacao.Turmas;

public sealed class OfertaJaExisteException() : ConflitoNegocioException("Essa disciplina já é ofertada nessa turma.") { }