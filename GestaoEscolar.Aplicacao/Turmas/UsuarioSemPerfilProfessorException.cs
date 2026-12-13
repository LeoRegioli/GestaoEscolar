using GestaoEscolar.Dominio.Excecoes;

namespace GestaoEscolar.Aplicacao.Turmas;

public sealed class UsuarioSemPerfilProfessorException(): ValidacaoNegocioException("O usuário informado precisa ter o perfil Professor.")
{
}