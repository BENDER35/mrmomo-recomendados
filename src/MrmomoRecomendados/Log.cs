namespace MrmomoRecomendados;

public static class Log
{
    public static bool Verbose { get; set; }

    public static void Info(string message) => Console.WriteLine(message);

    public static void Warn(string message) => Console.Error.WriteLine("AVISO: " + message);

    public static void Error(string message) => Console.Error.WriteLine("ERROR: " + message);

    public static void VerboseLine(string message)
    {
        if (Verbose)
        {
            Console.WriteLine("  · " + message);
        }
    }
}
