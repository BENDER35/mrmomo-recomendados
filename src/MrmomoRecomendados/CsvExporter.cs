using System.Text;

namespace MrmomoRecomendados;

/// <summary>
/// Escribe el CSV en UTF-8 con BOM y saltos de línea CRLF para que Excel en
/// Windows muestre correctamente los acentos y las columnas.
/// </summary>
public static class CsvExporter
{
    public const string Header =
        "tipo,posicion,titulo,autores,anio,coleccion,clasificacion,paginas,isbn,url,portada";

    public static string Build(IEnumerable<RecommendationRow> rows)
    {
        ArgumentNullException.ThrowIfNull(rows);

        var sb = new StringBuilder();
        sb.Append(Header).Append("\r\n");

        foreach (var row in rows)
        {
            var book = row.Book;
            sb.Append(Escape(row.Tipo)).Append(',')
              .Append(row.Posicion.ToString(System.Globalization.CultureInfo.InvariantCulture)).Append(',')
              .Append(Escape(book.Title)).Append(',')
              .Append(Escape(book.AuthorsText)).Append(',')
              .Append(book.Year.ToString(System.Globalization.CultureInfo.InvariantCulture)).Append(',')
              .Append(Escape(book.Collection ?? string.Empty)).Append(',')
              .Append(Escape(book.Classification ?? string.Empty)).Append(',')
              .Append(book.Pages?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).Append(',')
              .Append(Escape(book.Isbn ?? string.Empty)).Append(',')
              .Append(Escape(book.Url)).Append(',')
              .Append(Escape(book.Cover ?? string.Empty))
              .Append("\r\n");
        }

        return sb.ToString();
    }

    public static void WriteFile(string path, IEnumerable<RecommendationRow> rows)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        var fullPath = Path.GetFullPath(path);
        var directory = Path.GetDirectoryName(fullPath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        // UTF-8 con BOM: imprescindible para que Excel (Windows) detecte bien
        // los caracteres españoles sin importar la configuración regional.
        File.WriteAllText(fullPath, Build(rows), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
    }

    public static string Escape(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        var needsQuotes = value.IndexOfAny(new[] { ',', '"', '\r', '\n' }) >= 0;
        if (!needsQuotes)
        {
            return value;
        }

        return "\"" + value.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"";
    }
}
