using System.Text.Json.Serialization;

namespace MrmomoRecomendados;

/// <summary>
/// Un libro tal y como aparece en el catálogo de mrmomo.es.
/// Los nombres de las propiedades JSON coinciden con los de la web.
/// </summary>
public sealed class Book
{
    [JsonPropertyName("slug")]
    public string Slug { get; set; } = string.Empty;

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("authors")]
    public List<string> Authors { get; set; } = new();

    [JsonPropertyName("authorKeys")]
    public List<string> AuthorKeys { get; set; } = new();

    [JsonPropertyName("cover")]
    public string? Cover { get; set; }

    [JsonPropertyName("year")]
    public int Year { get; set; }

    [JsonPropertyName("collection")]
    public string? Collection { get; set; }

    [JsonPropertyName("classification")]
    public string? Classification { get; set; }

    [JsonPropertyName("pages")]
    public int? Pages { get; set; }

    [JsonPropertyName("isbn")]
    public string? Isbn { get; set; }

    [JsonIgnore]
    public string AuthorsText => Authors.Count == 0 ? string.Empty : string.Join("; ", Authors);

    [JsonIgnore]
    public string Url => string.IsNullOrWhiteSpace(Slug)
        ? string.Empty
        : $"https://mrmomo.es/libros/{Slug}";
}
