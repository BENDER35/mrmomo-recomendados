using System.Globalization;
using System.Net;
using System.Text;

namespace MrmomoRecomendados;

public static class CatalogDownloader
{
    public static async Task<string> DownloadAsync(
        HttpClient client,
        string url,
        int retries,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentException.ThrowIfNullOrWhiteSpace(url);
        retries = Math.Max(1, retries);

        Exception? lastError = null;

        for (var attempt = 1; attempt <= retries; attempt++)
        {
            try
            {
                using var response = await client.GetAsync(
                    url,
                    HttpCompletionOption.ResponseHeadersRead,
                    cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    throw new HttpRequestException(
                        $"La web respondió {(int)response.StatusCode} {response.ReasonPhrase}.");
                }

                return await response.Content.ReadAsStringAsync(cancellationToken);
            }
            catch (Exception ex) when (
                !cancellationToken.IsCancellationRequested &&
                ex is HttpRequestException or TaskCanceledException)
            {
                lastError = ex;
                if (attempt < retries)
                {
                    var delay = TimeSpan.FromSeconds(Math.Min(8, Math.Pow(2, attempt - 1)));
                    Log.Warn($"Intento {attempt}/{retries} fallido ({ex.Message}). Reintentando en {delay.TotalSeconds:0} s...");
                    await Task.Delay(delay, cancellationToken);
                }
            }
        }

        throw new HttpRequestException(
            $"No se pudo descargar el catálogo después de {retries} intento(s): {lastError?.Message}",
            lastError);
    }

    public static HttpClient CreateHttpClient(TimeSpan timeout)
    {
        var handler = new HttpClientHandler
        {
            AutomaticDecompression = DecompressionMethods.All,
            AllowAutoRedirect = true,
            MaxAutomaticRedirections = 5
        };

        var client = new HttpClient(handler)
        {
            Timeout = timeout
        };

        client.DefaultRequestHeaders.UserAgent.ParseAdd(
            "MrmomoRecomendados/1.0 (+https://github.com/BENDER35/mrmomo-recomendados)");
        client.DefaultRequestHeaders.Accept.ParseAdd("text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8");
        client.DefaultRequestHeaders.AcceptLanguage.ParseAdd("es-ES,es;q=0.9,en;q=0.8");
        return client;
    }
}

public sealed class CliOptions
{
    public string Output { get; init; } = "recomendados_mrmomo.csv";
    public int PerType { get; init; } = RecommendationService.DefaultPerType;
    public string TypeBy { get; init; } = RecommendationService.DefaultTypeBy;
    public string Sort { get; init; } = RecommendationService.DefaultSort;
    public bool IncludeUncollected { get; init; } = true;
    public string Url { get; init; } = "https://mrmomo.es/catalogo";
    public string? Fixture { get; init; }
    public int TimeoutSeconds { get; init; } = 30;
    public int Retries { get; init; } = 3;
    public bool Verbose { get; init; }
    public bool ShowHelp { get; init; }
    public bool ShowVersion { get; init; }

    public static CliOptions Parse(string[] args)
    {
        var output = "recomendados_mrmomo.csv";
        var perType = RecommendationService.DefaultPerType;
        var typeBy = RecommendationService.DefaultTypeBy;
        var sort = RecommendationService.DefaultSort;
        var includeUncollected = true;
        var url = "https://mrmomo.es/catalogo";
        string? fixture = null;
        var timeoutSeconds = 30;
        var retries = 3;
        var verbose = false;
        var help = false;
        var version = false;

        for (var i = 0; i < args.Length; i++)
        {
            var arg = args[i];
            switch (arg)
            {
                case "-h":
                case "--help":
                    help = true;
                    break;
                case "--version":
                    version = true;
                    break;
                case "-v":
                case "--verbose":
                    verbose = true;
                    break;
                case "-o":
                case "--output":
                    output = NextValue(args, ref i, arg);
                    break;
                case "-n":
                case "--per-type":
                    perType = ParseNonNegativeInt(NextValue(args, ref i, arg), arg);
                    break;
                case "--all":
                    perType = 0;
                    break;
                case "-t":
                case "--type-by":
                    typeBy = RecommendationService.NormalizeTypeBy(NextValue(args, ref i, arg));
                    break;
                case "-s":
                case "--sort":
                    sort = RecommendationService.NormalizeSort(NextValue(args, ref i, arg));
                    break;
                case "--include-uncollected":
                    includeUncollected = true;
                    break;
                case "--no-include-uncollected":
                case "--only-collected":
                    includeUncollected = false;
                    break;
                case "--url":
                    url = NextValue(args, ref i, arg);
                    break;
                case "--fixture":
                    fixture = NextValue(args, ref i, arg);
                    break;
                case "--timeout":
                    timeoutSeconds = ParsePositiveInt(NextValue(args, ref i, arg), arg);
                    break;
                case "--retries":
                    retries = ParsePositiveInt(NextValue(args, ref i, arg), arg);
                    break;
                default:
                    throw new CliException($"Opción desconocida: '{arg}'. Usa --help para ver la ayuda.");
            }
        }

        if (!Uri.TryCreate(url, UriKind.Absolute, out var parsedUrl) ||
            (parsedUrl.Scheme != Uri.UriSchemeHttp && parsedUrl.Scheme != Uri.UriSchemeHttps))
        {
            throw new CliException($"La URL no es válida: '{url}'.");
        }

        if (string.IsNullOrWhiteSpace(output))
        {
            throw new CliException("La ruta de salida no puede estar vacía.");
        }

        return new CliOptions
        {
            Output = output,
            PerType = perType,
            TypeBy = typeBy,
            Sort = sort,
            IncludeUncollected = includeUncollected,
            Url = url,
            Fixture = fixture,
            TimeoutSeconds = timeoutSeconds,
            Retries = retries,
            Verbose = verbose,
            ShowHelp = help,
            ShowVersion = version
        };
    }

    private static string NextValue(string[] args, ref int index, string option)
    {
        if (index + 1 >= args.Length || args[index + 1].StartsWith('-'))
        {
            throw new CliException($"Falta el valor de la opción {option}.");
        }

        return args[++index];
    }

    private static int ParseNonNegativeInt(string value, string option)
    {
        if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number) || number < 0)
        {
            throw new CliException($"El valor de {option} debe ser un número entero mayor o igual que 0.");
        }

        return number;
    }

    private static int ParsePositiveInt(string value, string option)
    {
        if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number) || number < 1)
        {
            throw new CliException($"El valor de {option} debe ser un número entero mayor que 0.");
        }

        return number;
    }
}

public sealed class CliException : Exception
{
    public CliException(string message) : base(message)
    {
    }
}

public static class Program
{
    public const string AppVersion = "1.0.0";

    public static async Task<int> Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        CliOptions options;
        try
        {
            options = CliOptions.Parse(args);
        }
        catch (CliException ex)
        {
            Log.Error(ex.Message);
            Console.Error.WriteLine("Usa --help para ver la ayuda.");
            return 2;
        }
        catch (ArgumentException ex)
        {
            Log.Error(ex.Message);
            Console.Error.WriteLine("Usa --help para ver la ayuda.");
            return 2;
        }

        if (options.ShowHelp)
        {
            PrintHelp();
            return 0;
        }

        if (options.ShowVersion)
        {
            Console.WriteLine($"MrmomoRecomendados {AppVersion}");
            return 0;
        }

        Log.Verbose = options.Verbose;

        using var cancellation = new CancellationTokenSource();
        ConsoleCancelEventHandler? handler = null;
        handler = (_, eventArgs) =>
        {
            eventArgs.Cancel = true;
            Log.Warn("Cancelado por el usuario.");
            cancellation.Cancel();
        };
        Console.CancelKeyPress += handler;

        try
        {
            string html;
            if (!string.IsNullOrWhiteSpace(options.Fixture))
            {
                var fixturePath = Path.GetFullPath(options.Fixture);
                Log.Info($"Fuente: archivo local {fixturePath}");
                html = await File.ReadAllTextAsync(fixturePath, cancellation.Token);
            }
            else
            {
                Log.Info($"Fuente: {options.Url}");
                using var http = CatalogDownloader.CreateHttpClient(TimeSpan.FromSeconds(options.TimeoutSeconds));
                html = await CatalogDownloader.DownloadAsync(
                    http,
                    options.Url,
                    options.Retries,
                    cancellation.Token);
            }

            Log.VerboseLine($"HTML recibido: {html.Length:N0} caracteres.");

            var books = CatalogParser.Parse(html);
            Log.Info($"Libros encontrados: {books.Count:N0}");

            var rows = RecommendationService.Build(
                books,
                options.TypeBy,
                options.PerType,
                options.Sort,
                options.IncludeUncollected);

            if (rows.Count == 0)
            {
                Log.Warn("No se generó ninguna recomendación. Revisa los filtros.");
                return 1;
            }

            CsvExporter.WriteFile(options.Output, rows);
            var fullOutput = Path.GetFullPath(options.Output);

            var typeCount = rows.Select(r => r.Tipo).Distinct(StringComparer.OrdinalIgnoreCase).Count();
            var perTypeText = options.PerType == 0 ? "todos" : options.PerType.ToString(CultureInfo.InvariantCulture);

            Log.Info($"Tipos de libro: {typeCount:N0} (agrupados por {TypeByLabel(options.TypeBy)})");
            Log.Info($"Recomendados por tipo: {perTypeText}");
            Log.Info($"Filas escritas: {rows.Count:N0}");
            Log.Info($"CSV guardado en: {fullOutput}");

            if (options.Verbose)
            {
                foreach (var group in rows.GroupBy(r => r.Tipo, StringComparer.OrdinalIgnoreCase))
                {
                    Log.VerboseLine($"{group.Key}: {group.Count()} recomendado(s)");
                }
            }

            return 0;
        }
        catch (OperationCanceledException)
        {
            Log.Error("Operación cancelada.");
            return 130;
        }
        catch (Exception ex)
        {
            Log.Error(ex.Message);
            if (options.Verbose)
            {
                Console.Error.WriteLine(ex);
            }

            return 1;
        }
        finally
        {
            Console.CancelKeyPress -= handler;
        }
    }

    private static string TypeByLabel(string typeBy) => typeBy switch
    {
        "collection" => "colección",
        "classification" => "clasificación",
        "year" => "año",
        _ => typeBy
    };

    private static void PrintHelp()
    {
        Console.WriteLine("""
        Mr. Momo — Recomendados por tipo de libro
        =========================================

        Descarga el catálogo de https://mrmomo.es/catalogo, agrupa los libros
        por tipo (colección, clasificación o año) y guarda una selección de
        recomendados en un archivo CSV.

        Uso:
          MrmomoRecomendados [opciones]

        Opciones:
          -o, --output <ruta>        Archivo CSV de salida
                                     (por defecto: recomendados_mrmomo.csv)
          -n, --per-type <número>    Recomendados por cada tipo (por defecto: 5)
              --all                  Incluye todos los libros de cada tipo
          -t, --type-by <modo>       collection | classification | year
                                     (por defecto: collection)
          -s, --sort <modo>          recent | title | pages
                                     (por defecto: recent)
              --include-uncollected  Incluye libros sin colección (por defecto)
              --only-collected       Omite los libros sin colección
              --url <url>            URL del catálogo
                                     (por defecto: https://mrmomo.es/catalogo)
              --fixture <ruta>       Usa un HTML local en vez de descargar la web
              --timeout <segundos>   Tiempo máximo de la petición (por defecto: 30)
              --retries <número>     Reintentos de descarga (por defecto: 3)
          -v, --verbose              Muestra información detallada
              --version              Muestra la versión
          -h, --help                 Muestra esta ayuda

        Ejemplos:
          MrmomoRecomendados
          MrmomoRecomendados --per-type 10 --output recomendados.csv
          MrmomoRecomendados --type-by classification --all
          MrmomoRecomendados --fixture catalogo.html --verbose

        Códigos de salida:
          0 = correcto, 1 = error de descarga/datos, 2 = error de opciones,
          130 = cancelado por el usuario.
        """);
    }
}
