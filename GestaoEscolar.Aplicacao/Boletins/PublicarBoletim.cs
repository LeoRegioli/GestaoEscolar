using GestaoEscolar.Dominio.Boletins;

namespace GestaoEscolar.Aplicacao.Boletins;

public sealed class PublicarBoletim(PrepararBoletim prepararBoletim,IRepositorioBoletins repositorio)
{
    public async Task<Boletim> ExecutarAsync(ChaveBoletim chave,CancellationToken cancellationToken)
    {
        var boletim = await repositorio.ObterAsync(chave, cancellationToken) ?? CriarBoletim(chave);
        var resultados = await prepararBoletim.ExecutarAsync(boletim);
        boletim.Publicar(resultados);
        await repositorio.SalvarAsync(boletim, cancellationToken);
        return boletim;
    }

    private static Boletim CriarBoletim(ChaveBoletim chave)
    {
        return new Boletim
        {
            AlunoId = chave.AlunoId,
            AnoLetivo = chave.AnoLetivo,
            Bimestre = chave.Bimestre
        };
    }
}