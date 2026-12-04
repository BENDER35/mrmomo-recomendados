using System.Text.Json;
using System.Text.RegularExpressions;

namespace MrmomoRecomendados;

/// <summary>
/// Extrae los libros del catálogo a partir del HTML de Next.js.
///
/// La web de Mr. Momo es una aplicación Next.js (App Router). Los datos no
/// están en una API pública: vienen incrustados en el HTML dentro de las
/// llamadas <c>self.__next_f.push([1,"..."])</c> del protocolo Flight.
/// Este parser localiza esas cadenas, las desescapa y extrae el array
/// <c>"books"</c>.
/// </summary>
public static class CatalogParser
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        AllowTrailingCommas = true,
        ReadCommentHandling = JsonCommentHandling.Skip
    };

    // Captura el literal de cadena JavaScript completo, con sus escapes.
    private static readonly Regex FlightPushRegex = new(
        @"self\.__next_f\.push\(\[1,(""(?:[^""\\]|\\.)*"")\]\)</script>",
        RegexOptions.Compiled | RegexOptions.Singleline | RegexOptions.CultureInvariant);

    public static IReadOnlyList<Book> Parse(string html)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(html);

        var allBooks = new List<Book>();
        var payloads = 0;

        foreach (Match match in FlightPushRegex.Matches(html))
        {
            string payload;
            try
            {
                payload = JsonSerializer.Deserialize<string>(match.Groups[1].Value) ?? string.Empty;
            }
            catch (JsonException)
            {
                // Una cadena Flight corrupta no debe impedir probar las demás.
                continue;
            }

            if (payload.Length == 0 || !payload.Contains("\"books\"", StringComparison.Ordinal))
            {
                continue;
            }

            payloads++;
            foreach (var booksJson in ExtractArraysAfterProperty(payload, "books"))
            {
                try
                {
                    var books = JsonSerializer.Deserialize<List<Book>>(booksJson, JsonOptions);
                    if (books is { Count: > 0 })
                    {
                        allBooks.AddRange(books);
                    }
                }
                catch (JsonException)
                {
                    // Probamos con el siguiente bloque de datos.
                }
            }
        }

        if (allBooks.Count == 0)
        {
            throw new InvalidDataException(
                "No se ha encontrado ningún libro en el HTML. " +
                "Puede que la web haya cambiado de estructura o que la respuesta no sea el catálogo.");
        }

        var unique = Deduplicate(allBooks);
        Log.VerboseLine($"Payloads Flight con datos de catálogo: {payloads}. Libros únicos: {unique.Count}.");
        return unique;
    }

    /// <summary>
    /// Devuelve cada array JSON que aparece inmediatamente después de
    /// <c>"propiedad":</c>. El emparejamiento de corchetes respeta cadenas y
    /// caracteres de escape, por lo que funciona con títulos que contienen
    /// corchetes, comas o comillas.
    /// </summary>
    public static IEnumerable<string> ExtractArraysAfterProperty(string json, string property)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(json);
        ArgumentException.ThrowIfNullOrWhiteSpace(property);

        var marker = $"\"{property}\":";
        var searchFrom = 0;

        while (searchFrom < json.Length)
        {
            var markerIndex = json.IndexOf(marker, searchFrom, StringComparison.Ordinal);
            if (markerIndex < 0)
            {
                yield break;
            }

            var openIndex = markerIndex + marker.Length;
            while (openIndex < json.Length && char.IsWhiteSpace(json[openIndex]))
            {
                openIndex++;
            }

            if (openIndex >= json.Length || json[openIndex] != '[')
            {
                searchFrom = markerIndex + marker.Length;
                continue;
            }

            var closeIndex = FindMatchingBracket(json, openIndex);
            if (closeIndex < 0)
            {
                yield break;
            }

            yield return json[openIndex..(closeIndex + 1)];
            searchFrom = closeIndex + 1;
        }
    }

    private static int FindMatchingBracket(string text, int openIndex)
    {
        var depth = 0;
        var inString = false;
        var escaped = false;

        for (var i = openIndex; i < text.Length; i++)
        {
            var c = text[i];

            if (inString)
            {
                if (escaped)
                {
                    escaped = false;
                }
                else if (c == '\\')
                {
                    escaped = true;
                }
                else if (c == '"')
                {
                    inString = false;
                }

                continue;
            }

            if (c == '"')
            {
                inString = true;
            }
            else if (c == '[')
            {
                depth++;
            }
            else if (c == ']')
            {
                depth--;
                if (depth == 0)
                {
                    return i;
                }
            }
        }

        return -1;
    }

    private static List<Book> Deduplicate(IEnumerable<Book> books)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var result = new List<Book>();

        foreach (var book in books)
        {
            if (string.IsNullOrWhiteSpace(book.Slug))
            {
                continue;
            }

            var key = string.IsNullOrWhiteSpace(book.Isbn)
                ? $"slug:{book.Slug.Trim()}"
                : $"isbn:{book.Isbn.Trim()}";

            if (seen.Add(key))
            {
                result.Add(book);
            }
        }

        return result;
    }
}
