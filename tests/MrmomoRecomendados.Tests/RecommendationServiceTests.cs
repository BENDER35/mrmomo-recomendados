using MrmomoRecomendados;

namespace MrmomoRecomendados.Tests;

public class RecommendationServiceTests
{
    private static readonly List<Book> Books =
    [
        Book("a", "Alfa", 2024, "Colección X", "Cuentos", 20),
        Book("b", "Beta", 2026, "Colección X", "Fantasía", 100),
        Book("c", "Gamma", 2025, "Colección Y", "Cuentos", 50),
        Book("d", "Delta", 2026, null, "Poesía", 30),
        Book("e", "Epsilon", 2020, null, "Cuentos", 10)
    ];

    [Fact]
    public void Build_AgrupaPorColeccionYOrdenaPorReciente()
    {
        var rows = RecommendationService.Build(Books, "collection", 1, "recent", includeUncollected: true);

        Assert.Equal(3, rows.Count);
        Assert.Equal("Beta", rows.Single(r => r.Tipo == "Colección X").Book.Title);
        Assert.Equal("Gamma", rows.Single(r => r.Tipo == "Colección Y").Book.Title);
        Assert.Equal("Delta", rows.Single(r => r.Tipo == "Sin colección").Book.Title);
    }

    [Fact]
    public void Build_PuedeOmitirLosLibrosSinColeccion()
    {
        var rows = RecommendationService.Build(Books, "collection", 5, "recent", includeUncollected: false);

        Assert.DoesNotContain(rows, r => r.Tipo == "Sin colección");
        Assert.Equal(3, rows.Count);
    }

    [Fact]
    public void Build_ConCeroPorTipoDevuelveTodos()
    {
        var rows = RecommendationService.Build(Books, "collection", 0, "recent", includeUncollected: true);

        Assert.Equal(5, rows.Count);
        Assert.Equal([1, 2], rows.Where(r => r.Tipo == "Colección X").Select(r => r.Posicion).ToArray());
    }

    [Fact]
    public void Build_AgrupaPorClasificacion()
    {
        var rows = RecommendationService.Build(Books, "classification", 1, "recent", includeUncollected: false);

        Assert.Equal(3, rows.Count);
        Assert.Equal("Delta", rows.Single(r => r.Tipo == "Poesía").Book.Title);
        Assert.Equal("Beta", rows.Single(r => r.Tipo == "Fantasía").Book.Title);
        Assert.Equal("Gamma", rows.Single(r => r.Tipo == "Cuentos").Book.Title);
    }

    [Fact]
    public void Build_AgrupaPorAnio()
    {
        var rows = RecommendationService.Build(Books, "year", 2, "title", includeUncollected: false);

        Assert.Equal("2026", rows.First(r => r.Tipo == "2026").Tipo);
        Assert.Equal(2, rows.Count(r => r.Tipo == "2026"));
        Assert.Equal("Beta", rows.First(r => r.Tipo == "2026").Book.Title);
    }

    [Fact]
    public void Build_OrdenaPorTituloYPaginas()
    {
        var byTitle = RecommendationService.Build(Books, "collection", 0, "title", includeUncollected: true);
        var byPages = RecommendationService.Build(Books, "collection", 1, "pages", includeUncollected: true);

        Assert.Equal(
            ["Alfa", "Beta"],
            byTitle.Where(r => r.Tipo == "Colección X").Select(r => r.Book.Title).ToArray());
        Assert.Equal("Beta", byPages.Single(r => r.Tipo == "Colección X").Book.Title);
    }

    [Fact]
    public void Build_RechazaModosDesconocidos()
    {
        Assert.Throws<ArgumentException>(() => RecommendationService.Build(Books, "autor"));
        Assert.Throws<ArgumentException>(() => RecommendationService.Build(Books, sort: "precio"));
    }

    private static Book Book(string slug, string title, int year, string? collection, string? classification, int pages) =>
        new()
        {
            Slug = slug,
            Title = title,
            Authors = ["Autora"],
            Year = year,
            Collection = collection,
            Classification = classification,
            Pages = pages,
            Isbn = "ISBN-" + slug
        };
}
