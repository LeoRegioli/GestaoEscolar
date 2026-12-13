using GestaoEscolar.Aplicacao.Boletins.Exportacao;
using GestaoEscolar.Dominio.Boletins;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;
using System.Globalization;

namespace GestaoEscolar.Infraestrutura.Boletins.Exportacao;

public sealed class ConstrutorBoletimPdf : IConstrutorBoletim
{
    private static readonly CultureInfo Cultura =
        CultureInfo.GetCultureInfo("pt-BR");

    private Document documento = null!;
    private Table tabela = null!;

    public void Iniciar(Boletim boletim)
    {
        documento = new Document();
        documento.Styles["Normal"]!.Font.Name = "Arial";

        var secao = documento.AddSection();

        CriarCabecalho(secao, boletim);
        CriarTabela(secao);
    }

    private static void CriarCabecalho(Section secao, Boletim boletim)
    {
        var titulo = secao.AddParagraph("Boletim Escolar");

        titulo.Format.Font.Size = 18;
        titulo.Format.Font.Bold = true;
        titulo.Format.SpaceAfter = Unit.FromCentimeter(1);

        secao.AddParagraph($"Aluno: {boletim.AlunoId}");
        secao.AddParagraph($"Ano letivo: {boletim.AnoLetivo}");
        secao.AddParagraph($"Bimestre: {(int)boletim.Bimestre}º");
        secao.AddParagraph();
    }

    private void CriarTabela(Section secao)
    {
        tabela = secao.AddTable();
        tabela.Borders.Width = 0.5;

        tabela.AddColumn(Unit.FromCentimeter(11));
        tabela.AddColumn(Unit.FromCentimeter(4));

        var cabecalho = tabela.AddRow();

        cabecalho.HeadingFormat = true;
        cabecalho.Shading.Color = Colors.LightGray;
        cabecalho.Format.Font.Bold = true;

        cabecalho.Cells[0].AddParagraph("Disciplina");
        cabecalho.Cells[1].AddParagraph("Média");
    }

    public void AdicionarDisciplina(ResultadoDisciplina resultado)
    {
        var linha = tabela.AddRow();
        var media = resultado.MediaPublicada.ToString("0.00", Cultura);

        linha.Cells[0].AddParagraph(resultado.DisciplinaId.ToString());
        linha.Cells[1].AddParagraph(media);
    }

    public byte[] Finalizar()
    {
        var renderizador = new PdfDocumentRenderer
        {
            Document = documento
        };

        renderizador.RenderDocument();

        using var arquivo = new MemoryStream();

        renderizador.PdfDocument.Save(arquivo, false);

        return arquivo.ToArray();
    }
}