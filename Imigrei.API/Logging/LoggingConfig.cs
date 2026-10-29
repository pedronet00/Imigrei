using System.Text.RegularExpressions;
using Serilog;
using Serilog.Core;
using Serilog.Events;
using Serilog.Sinks.Grafana.Loki;

namespace Imigrei.API.Logging;

public static class LoggingConfig
{
    public static void AddImigreiLogging(this WebApplicationBuilder builder) =>
        builder.Services.AddSerilog((services, logger) => logger
            .ReadFrom.Configuration(builder.Configuration)
            .ReadFrom.Services(services)
            .Enrich.FromLogContext()
            .Enrich.With<MascaramentoDadosPessoaisEnricher>()
            .AddLoki(builder.Configuration["Loki:Url"], builder.Environment.EnvironmentName));

    // Só envia para o Loki quando Loki:Url está configurado (em dev fica só no console).
    // Labels de baixa cardinalidade; CorrelationId, UsuarioId etc. vão como campos do JSON.
    private static LoggerConfiguration AddLoki(this LoggerConfiguration logger, string? lokiUrl, string environment)
    {
        if (string.IsNullOrWhiteSpace(lokiUrl)) return logger;

        return logger
            .Enrich.WithProperty("Application", "Imigrei")
            .Enrich.WithProperty("Environment", environment)
            .WriteTo.GrafanaLoki(lokiUrl, labels:
            [
                new LokiLabel { Key = "app", Value = "imigrei" },
                new LokiLabel { Key = "environment", Value = environment }
            ]);
    }
}

/// <summary>Mascara CPF/CNPJ, e-mail e telefone nas propriedades dos logs (LGPD).</summary>
public sealed partial class MascaramentoDadosPessoaisEnricher : ILogEventEnricher
{
    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        foreach (var (nome, valor) in logEvent.Properties.ToList())
        {
            if (valor is ScalarValue { Value: string texto } && Mascarar(texto) is var mascarado && mascarado != texto)
                logEvent.AddOrUpdateProperty(new LogEventProperty(nome, new ScalarValue(mascarado)));
        }
    }

    public static string Mascarar(string texto)
    {
        texto = Email().Replace(texto, m => $"{m.Groups[1].Value[..1]}***@{m.Groups[2].Value}");
        texto = Cnpj().Replace(texto, "**.***.***/****-**");
        texto = Cpf().Replace(texto, "***.***.***-**");
        texto = Telefone().Replace(texto, "(**) *****-****");
        return texto;
    }

    [GeneratedRegex(@"([A-Za-z0-9._%+-]+)@([A-Za-z0-9.-]+\.[A-Za-z]{2,})")]
    private static partial Regex Email();

    [GeneratedRegex(@"\b\d{2}\.?\d{3}\.?\d{3}/?\d{4}-?\d{2}\b")]
    private static partial Regex Cnpj();

    [GeneratedRegex(@"\b\d{3}\.?\d{3}\.?\d{3}-?\d{2}\b")]
    private static partial Regex Cpf();

    [GeneratedRegex(@"\(?\b\d{2}\)?\s?9?\d{4}-?\d{4}\b")]
    private static partial Regex Telefone();
}
