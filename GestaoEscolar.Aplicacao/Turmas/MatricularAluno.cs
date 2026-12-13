using GestaoEscolar.Aplicacao.Usuarios;
using GestaoEscolar.Dominio.Excecoes;
using GestaoEscolar.Dominio.Turmas;
using GestaoEscolar.Dominio.Usuarios.Enums;

namespace GestaoEscolar.Aplicacao.Turmas;

public sealed class MatricularAluno(IRepositorioMatriculas matriculas, IRepositorioUsuarios usuarios)
{
    public async Task ExecutarAsync(Matricula matricula, CancellationToken cancellationToken)
    {
        await ValidarAlunoAsync(matricula.AlunoId, cancellationToken);
        await ValidarMatriculaAsync(matricula, cancellationToken);
        await matriculas.AdicionarAsync(matricula, cancellationToken);
    }

    private async Task ValidarAlunoAsync(Guid alunoId, CancellationToken cancellationToken)
    {
        var aluno = await usuarios.ObterPorIdAsync(alunoId, cancellationToken) ?? throw new RecursoNaoEncontradoException("Aluno não encontrado.");

        if (!aluno.PossuiPerfil(PerfilUsuario.Aluno))
            throw new ValidacaoNegocioException("O usuário informado não possui perfil de aluno.");
    }

    private async Task ValidarMatriculaAsync(Matricula matricula, CancellationToken cancellationToken)
    {
        if (!await matriculas.TurmaExisteAsync(matricula.TurmaId, cancellationToken))
            throw new RecursoNaoEncontradoException("Turma não encontrada.");

        if (await matriculas.PossuiMatriculaNoAnoAsync(matricula, cancellationToken))
            throw new ConflitoNegocioException("O aluno já possui matrícula neste ano letivo.");
    }
}