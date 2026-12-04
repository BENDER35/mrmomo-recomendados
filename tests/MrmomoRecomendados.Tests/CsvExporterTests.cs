using System.Text;
using MrmomoRecomendados;

namespace MrmomoRecomendados.Tests;

public class CsvExporterTests
{
    [Fact]
    public void Build_EscribeCabeceraYEscapaCampos()
    {
        var book = new Book
        {
            Slug = "libro",
            Title = "Título, con \"comillas\"",
            Authors = ["Autora Uno", "Autor Dos"],
            Year = 2026,
            Collection = "Abrazos",
            Classification = "Cuentos",
            Pages = 40,
            Isbn = "9780000000001"
        };

        var csv = CsvExporter.Build([new RecommendationRow("Abrazos", 1, book)]);

        Assert.StartsWith(CsvExporter.Header + "\r\n", csv, StringComparison.Ordinal);
        Assert.Contains("\"Título, con \"\"comillas\"\"\"", csv);
        Assert.Contains("Autora Uno; Autor Dos", csv);
        Assert.Contains("https://mrmomo.es/libros/libro", csv);
    }

    [Fact]
    public void WriteFile_UsaUtf8ConBom()
    {
        var path = Path.Combine(Path.GetTempPath(), "mrmomo-test-" + Guid.NewGuid().ToString("N") + ".csv");
        try
        {
            CsvExporter.WriteFile(path, []);
            var bytes = File.ReadAllBytes(path);

            Assert.True(bytes.Length >= 3);
            Assert.Equal(0xEF, bytes[0]);
            Assert.Equal(0xBB, bytes[1]);
            Assert.Equal(0xBF, bytes[2]);
            Assert.Equal(CsvExporter.Header + "\r\n", Encoding.UTF8.GetString(bytes[3..]));
        }
        finally
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }

    [Theory]
    [InlineData("simple", "simple")]
    [InlineData("con,coma", "\"con,coma\"")]
    [InlineData("con\nsalto", "\"con\nsalto\"")]
    [InlineData("con\"comilla", "\"con\"\"comilla\"")]
    public void Escape_FuncionaConCasosLimite(string input, string expected)
    {
        Assert.Equal(expected, CsvExporter.Escape(input));
    }
}
