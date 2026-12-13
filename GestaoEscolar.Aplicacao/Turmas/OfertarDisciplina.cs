using GestaoEscolar.Dominio.Excecoes;
using GestaoEscolar.Dominio.Turmas;

namespace GestaoEscolar.Aplicacao.Turmas;

public sealed class OfertarDisciplina(IRepositorioOfertasDisciplinas ofertas)
{
    public async Task<OfertaDisciplina> ExecutarAsync(ChaveOferta chave, CancellationToken cancellationToken)
    {
        await ValidarOfertaAsync(chave, cancellationToken);
        var oferta = new OfertaDisciplina(chave.TurmaId, chave.DisciplinaId);
        await ofertas.AdicionarAsync(oferta, cancellationToken);
        return oferta;
    }

    private async Task ValidarOfertaAsync(ChaveOferta chave, CancellationToken cancellationToken)
    {
        if (!await ofertas.TurmaExisteAsync(chave.TurmaId, cancellationToken))
            throw new RecursoNaoEncontradoException("Turma não encontrada.");

        if (!await ofertas.DisciplinaExisteAsync(chave.DisciplinaId, cancellationToken))
            throw new RecursoNaoEncontradoException("Disciplina não encontrada.");

        var ofertaExistente = await ofertas.ObterAsync(chave, cancellationToken);
        if (ofertaExistente is not null)
            throw new OfertaJaExisteException();
    }
}