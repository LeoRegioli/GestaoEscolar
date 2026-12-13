using GestaoEscolar.Dominio.Boletins;

namespace GestaoEscolar.Aplicacao.Boletins.Exportacao;

public sealed class ExportarBoletim
{
    public byte[] Executar(Boletim boletim, IConstrutorBoletim construtor)
    {
        if (boletim.DataPublicacao is null)
            throw new InvalidOperationException("Publique o boletim antes de exportá-lo.");

        construtor.Iniciar(boletim);

        foreach (var resultado in boletim.ResultadosPublicados)
            construtor.AdicionarDisciplina(resultado);

        return construtor.Finalizar();
    }
}