using MrmomoRecomendados;

namespace MrmomoRecomendados.Tests;

public class CliOptionsTests
{
    [Fact]
    public void Parse_UsaValoresPorDefecto()
    {
        var options = CliOptions.Parse([]);

        Assert.Equal("recomendados_mrmomo.csv", options.Output);
        Assert.Equal(5, options.PerType);
        Assert.Equal("collection", options.TypeBy);
        Assert.Equal("recent", options.Sort);
        Assert.True(options.IncludeUncollected);
        Assert.Equal("https://mrmomo.es/catalogo", options.Url);
    }

    [Fact]
    public void Parse_LeeOpcionesCompletas()
    {
        var options = CliOptions.Parse(
        [
            "--output", "salida.csv",
            "--per-type", "10",
            "--type-by", "clasificación",
            "--sort", "título",
            "--only-collected",
            "--url", "https://example.test/catalogo",
            "--timeout", "12",
            "--retries", "5",
            "--verbose"
        ]);

        Assert.Equal("salida.csv", options.Output);
        Assert.Equal(10, options.PerType);
        Assert.Equal("classification", options.TypeBy);
        Assert.Equal("title", options.Sort);
        Assert.False(options.IncludeUncollected);
        Assert.Equal("https://example.test/catalogo", options.Url);
        Assert.Equal(12, options.TimeoutSeconds);
        Assert.Equal(5, options.Retries);
        Assert.True(options.Verbose);
    }

    [Fact]
    public void Parse_AllPoneCeroPorTipo()
    {
        Assert.Equal(0, CliOptions.Parse(["--all"]).PerType);
    }

    [Theory]
    [InlineData("--per-type", "-1")]
    [InlineData("--per-type", "abc")]
    [InlineData("--timeout", "0")]
    [InlineData("--url", "no-es-una-url")]
    [InlineData("--desconocida", null)]
    public void Parse_RechazaValoresInvalidos(string option, string? value)
    {
        var args = value is null ? new[] { option } : new[] { option, value };

        Assert.ThrowsAny<Exception>(() => CliOptions.Parse(args));
    }
}
