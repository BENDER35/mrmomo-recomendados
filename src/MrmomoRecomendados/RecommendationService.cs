namespace MrmomoRecomendados;

public sealed record RecommendationRow(string Tipo, int Posicion, Book Book);

/// <summary>
/// Construye la lista de recomendados. La regla es deliberadamente sencilla,
/// explicable y reproducible: dentro de cada tipo se ordenan los libros por
/// el criterio elegido (por defecto, el más reciente primero) y se toman los
/// primeros N. Así la selección no depende de votos, cookies ni datos
/// personales.
/// </summary>
public static class RecommendationService
{
    public const int DefaultPerType = 5;
    public const string DefaultTypeBy = "collection";
    public const string DefaultSort = "recent";

    public static IReadOnlyList<RecommendationRow> Build(
        IEnumerable<Book> books,
        string typeBy = DefaultTypeBy,
        int perType = DefaultPerType,
        string sort = DefaultSort,
        bool includeUncollected = true)
    {
        ArgumentNullException.ThrowIfNull(books);
        if (perType < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(perType), "El número por tipo no puede ser negativo.");
        }

        var normalizedType = NormalizeTypeBy(typeBy);
        var normalizedSort = NormalizeSort(sort);

        var grouped = books
            .Where(b => !string.IsNullOrWhiteSpace(b.Slug))
            .Select(b => new { Book = b, Tipo = GetTypeValue(b, normalizedType) })
            .Where(x => includeUncollected || !IsUncollected(x.Tipo, normalizedType))
            .GroupBy(x => x.Tipo, StringComparer.OrdinalIgnoreCase)
            .OrderBy(g => g.Key, StringComparer.Create(new System.Globalization.CultureInfo("es-ES"), ignoreCase: true));

        var rows = new List<RecommendationRow>();

        foreach (var group in grouped)
        {
            var ordered = SortBooks(group.Select(x => x.Book), normalizedSort);

            var selected = perType == 0
                ? ordered
                : ordered.Take(perType);

            var position = 1;
            foreach (var book in selected)
            {
                rows.Add(new RecommendationRow(group.Key, position++, book));
            }
        }

        return rows;
    }

    public static string NormalizeTypeBy(string value) => value.Trim().ToLowerInvariant() switch
    {
        "collection" or "coleccion" or "colección" or "tipo" => "collection",
        "classification" or "clasificacion" or "clasificación" or "genero" or "género" => "classification",
        "year" or "anio" or "año" => "year",
        _ => throw new ArgumentException(
            $"Modo de tipo no válido: '{value}'. Usa collection, classification o year.", nameof(value))
    };

    public static string NormalizeSort(string value) => value.Trim().ToLowerInvariant() switch
    {
        "recent" or "reciente" or "recientes" or "novedad" => "recent",
        "title" or "titulo" or "título" or "alfabetico" or "alfabético" => "title",
        "pages" or "paginas" or "páginas" => "pages",
        _ => throw new ArgumentException(
            $"Criterio de orden no válido: '{value}'. Usa recent, title o pages.", nameof(value))
    };

    private static string GetTypeValue(Book book, string typeBy) => typeBy switch
    {
        "collection" => string.IsNullOrWhiteSpace(book.Collection) ? "Sin colección" : book.Collection.Trim(),
        "classification" => string.IsNullOrWhiteSpace(book.Classification) ? "Sin clasificación" : book.Classification.Trim(),
        "year" => book.Year > 0 ? book.Year.ToString() : "Sin año",
        _ => throw new InvalidOperationException($"Tipo no soportado: {typeBy}")
    };

    private static bool IsUncollected(string tipo, string typeBy) => typeBy switch
    {
        "collection" => tipo.Equals("Sin colección", StringComparison.OrdinalIgnoreCase),
        "classification" => tipo.Equals("Sin clasificación", StringComparison.OrdinalIgnoreCase),
        "year" => tipo.Equals("Sin año", StringComparison.OrdinalIgnoreCase),
        _ => false
    };

    private static List<Book> SortBooks(IEnumerable<Book> books, string sort)
    {
        var titleComparer = StringComparer.Create(
            new System.Globalization.CultureInfo("es-ES"),
            ignoreCase: true);

        return sort switch
        {
            "recent" => books
                .OrderByDescending(b => b.Year)
                .ThenByDescending(b => b.Pages ?? 0)
                .ThenBy(b => b.Title, titleComparer)
                .ToList(),
            "title" => books
                .OrderBy(b => b.Title, titleComparer)
                .ThenByDescending(b => b.Year)
                .ToList(),
            "pages" => books
                .OrderByDescending(b => b.Pages ?? 0)
                .ThenByDescending(b => b.Year)
                .ThenBy(b => b.Title, titleComparer)
                .ToList(),
            _ => throw new InvalidOperationException($"Orden no soportado: {sort}")
        };
    }
}
