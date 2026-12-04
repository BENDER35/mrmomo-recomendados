using System.Text;
using System.Text.Json;
using MrmomoRecomendados;

namespace MrmomoRecomendados.Tests;

public class CatalogParserTests
{
    private const string SampleJson = """
    {
      "books": [
        {
          "slug": "libro-uno",
          "title": "Libro uno [con corchetes]",
          "authors": ["Autora Uno", "Autor Dos"],
          "authorKeys": ["Autora_Uno"],
          "cover": "https://example.test/uno.jpg",
          "year": 2026,
          "collection": "Abrazos",
          "classification": "Cuentos tradicionales",
          "pages": 40,
          "isbn": "9780000000001"
        },
        {
          "slug": "libro-dos",
          "title": "Libro dos, con coma y \"comillas\"",
          "authors": ["Autor Tres"],
          "authorKeys": ["Autor_Tres"],
          "cover": null,
          "year": 2025,
          "collection": "Adamantium",
          "classification": "Fantasía y realismo mágico (infantil/juvenil)",
          "pages": 120,
          "isbn": "9780000000002"
        },
        {
          "slug": "libro-tres",
          "title": "Libro tres",
          "authors": [],
          "authorKeys": [],
          "cover": "https://example.test/tres.jpg",
          "year": 2024,
          "collection": null,
          "classification": null,
          "pages": null,
          "isbn": null
        }
      ],
      "collections": []
    }
    """;

    [Fact]
    public void Parse_ExtraeLosLibrosDelPayloadFlight()
    {
        var html = BuildNextHtml(SampleJson);

        var books = CatalogParser.Parse(html);

        Assert.Equal(3, books.Count);
        Assert.Equal("Libro uno [con corchetes]", books[0].Title);
        Assert.Equal(2, books[0].Authors.Count);
        Assert.Equal("Cuentos tradicionales", books[0].Classification);
        Assert.Null(books[2].Collection);
        Assert.Equal("https://mrmomo.es/libros/libro-tres", books[2].Url);
    }

    [Fact]
    public void Parse_OmiteDuplicadosPorIsbn()
    {
        var duplicated = SampleJson.Replace(
            "\"slug\": \"libro-tres\"",
            "\"slug\": \"libro-tres-duplicado\"",
            StringComparison.Ordinal);
        var json = duplicated.Replace(
            "\"isbn\": null",
            "\"isbn\": \"9780000000001\"",
            StringComparison.Ordinal);
        var html = BuildNextHtml(json);

        var books = CatalogParser.Parse(html);

        Assert.Equal(2, books.Count);
    }

    [Fact]
    public void Parse_FallaConMensajeClaroSiNoHayLibros()
    {
        var html = "<html><body>Sin datos</body></html>";

        var exception = Assert.Throws<InvalidDataException>(() => CatalogParser.Parse(html));

        Assert.Contains("No se ha encontrado ningún libro", exception.Message);
    }

    [Fact]
    public void ExtractArraysAfterProperty_RespetaCorchetesDentroDeCadenas()
    {
        const string json = """{"books":[{"title":"a ] b [ c","slug":"x"}],"otra":[1,2]}""";

        var arrays = CatalogParser.ExtractArraysAfterProperty(json, "books").ToList();

        Assert.Single(arrays);
        Assert.Contains("a ] b [ c", arrays[0]);
    }

    [Fact]
    public void Parse_ToleraPayloadCorruptoYUsaElSiguiente()
    {
        var good = BuildNextHtml(SampleJson);
        var corrupt = "<script>self.__next_f.push([1,\"esto no es json\"])</script>";
        var html = corrupt + good;

        var books = CatalogParser.Parse(html);

        Assert.Equal(3, books.Count);
    }

    private static string BuildNextHtml(string json)
    {
        // JsonSerializer.Serialize convierte el JSON en un literal de cadena
        // JavaScript válido, con las comillas y barras escapadas.
        var literal = JsonSerializer.Serialize(json);
        return $"<html><script>self.__next_f.push([1,{literal}])</script></html>";
    }
}
