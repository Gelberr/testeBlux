// Services/EquipamentoExportService.cs
using System.Text;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using BluxApi.Models_Domain.Entities;
using iText.IO.Font.Constants;
using iText.Kernel.Font;

public class EquipamentoExportService
{
    // ✅ CSV
    public byte[] GerarCsv(List<Equipamento> equipamentos)
    {
        var sb = new StringBuilder();

        // Cabeçalho
        sb.AppendLine("Nome;Tipo;Série;Data de Aquisição;Status");

        // Linhas
        foreach (var e in equipamentos)
        {
            sb.AppendLine($"{e.EquipamentoNome};" +
                          $"{e.EquipamentoTipo};" +
                          $"{e.EquipamentoNumeroSerie};" +
                          $"{e.EquipamentoDataAquisicao:dd/MM/yyyy};" +
                          $"{e.EquipamentoStatus}");
        }

        return Encoding.UTF8.GetBytes(sb.ToString());
    }

    // ✅ PDF
    public byte[] GerarPdf(List<Equipamento> equipamentos)
    {
        try
        {
            using var ms = new MemoryStream();

            var writer = new PdfWriter(ms);
            writer.SetCloseStream(false); // 👈 impede o PdfWriter de fechar o MemoryStream

            var pdf = new PdfDocument(writer);
            var document = new Document(pdf);

            var fonteBold = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);
            var fonteNormal = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);

            // Título
            document.Add(new Paragraph("Relatório de Equipamentos")
                .SetFont(fonteBold)
                .SetFontSize(16)
                .SetTextAlignment(TextAlignment.CENTER));

            document.Add(new Paragraph($"Gerado em: {DateTime.Now:dd/MM/yyyy HH:mm}")
                .SetFont(fonteNormal)
                .SetFontSize(9)
                .SetTextAlignment(TextAlignment.CENTER));

            document.Add(new Paragraph("\n"));

            // Tabela com 5 colunas
            var tabela = new Table(UnitValue.CreatePercentArray(new float[] { 25, 15, 15, 20, 15 }))
                .UseAllAvailableWidth();

            // Cabeçalho da tabela
            foreach (var header in new[] { "Nome", "Tipo", "Série", "Data Aquisição", "Status" })
            {
                tabela.AddHeaderCell(new Cell().Add(new Paragraph(header).SetFont(fonteBold)));
            }

            // Linhas
            foreach (var e in equipamentos)
            {
                tabela.AddCell(e.EquipamentoNome ?? "-");
                tabela.AddCell(e.EquipamentoTipo ?? "-");
                tabela.AddCell(e.EquipamentoNumeroSerie ?? "-");
                tabela.AddCell(e.EquipamentoDataAquisicao?.ToString("dd/MM/yyyy") ?? "-");
                tabela.AddCell(e.EquipamentoStatus.ToString());
            }

            document.Add(tabela);
            document.Close();

            return ms.ToArray();
        }
        catch (Exception)
        {

            throw;
        }


    }

}
