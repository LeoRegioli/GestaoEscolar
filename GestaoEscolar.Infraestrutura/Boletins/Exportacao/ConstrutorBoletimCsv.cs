using System.Globalization;
using System.Text;
using GestaoEscolar.Aplicacao.Boletins.Exportacao;
using GestaoEscolar.Dominio.Boletins;

namespace GestaoEscolar.Infraestrutura.Boletins.Exportacao;

public sealed class ConstrutorBoletimCsv : IConstrutorBoletim
{
    private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("pt-BR");
    private readonly StringBuilder conteudo = new();
    private string dadosDoBoletim = string.Empty;

    public void Iniciar(Boletim boletim)
    {
        conteudo.Clear();
        conteudo.AppendLine("AlunoId;AnoLetivo;Bimestre;DisciplinaId;MediaPublicada");

        dadosDoBoletim =
            $"{boletim.AlunoId};{boletim.AnoLetivo};{(int)boletim.Bimestre}";
    }

    public void AdicionarDisciplina(ResultadoDisciplina resultado)
    {
        var media = resultado.MediaPublicada.ToString("0.00", Cultura);

        conteudo.AppendLine(
            $"{dadosDoBoletim};{resultado.DisciplinaId};{media}");
    }

    public byte[] Finalizar() => Encoding.UTF8.GetBytes(conteudo.ToString());
}