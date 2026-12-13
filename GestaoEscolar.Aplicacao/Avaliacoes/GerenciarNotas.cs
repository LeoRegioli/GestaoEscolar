using GestaoEscolar.Aplicacao.Turmas;
using GestaoEscolar.Dominio.Avaliacoes;
using GestaoEscolar.Dominio.Excecoes;
using GestaoEscolar.Dominio.Turmas;

namespace GestaoEscolar.Aplicacao.Avaliacoes;

public sealed class GerenciarNotas(IRepositorioAvaliacoes avaliacoes, IRepositorioMatriculas matriculas)
{
    public async Task LancarAsync(DadosLancamentoNota dados, CancellationToken cancellationToken)
    {
        var avaliacao = await ObterAvaliacaoValidadaAsync(dados, cancellationToken);
        avaliacao.LancarNota(dados.AlunoId, dados.Nota);
        await avaliacoes.SalvarAlteracoesAsync(cancellationToken);
    }

    public async Task CorrigirAsync(DadosLancamentoNota dados, CancellationToken cancellationToken)
    {
        var avaliacao = await ObterAvaliacaoValidadaAsync(dados, cancellationToken);
        avaliacao.CorrigirNota(dados.AlunoId, dados.Nota);
        await avaliacoes.SalvarAlteracoesAsync(cancellationToken);
    }

    private async Task<Avaliacao> ObterAvaliacaoValidadaAsync(DadosLancamentoNota dados, CancellationToken cancellationToken)
    {
        var resultado = await avaliacoes.ObterAsync(dados.AvaliacaoId, cancellationToken) ?? throw new RecursoNaoEncontradoException("Avaliação não encontrada.");

        var matricula = new Matricula(dados.AlunoId, resultado.TurmaId);

        if (!await matriculas.ExisteAsync(matricula, cancellationToken))
            throw new RecursoNaoEncontradoException("Aluno não matriculado nesta turma.");

        return resultado.Avaliacao;
    }
}