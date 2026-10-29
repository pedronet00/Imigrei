using Serilog.Context;

namespace Imigrei.API.Middleware;

/// <summary>
/// Define o CorrelationId da requisição (header X-Correlation-Id ou o TraceIdentifier)
/// e o inclui em todos os logs dela, para filtrar uma requisição inteira no Grafana.
/// </summary>
public sealed class CorrelationIdMiddleware(RequestDelegate next)
{
    public const string Header = "X-Correlation-Id";

    public async Task InvokeAsync(HttpContext context)
    {
        var recebido = context.Request.Headers[Header].ToString();
        if (EhValido(recebido)) context.TraceIdentifier = recebido;

        context.Response.OnStarting(() =>
        {
            context.Response.Headers[Header] = context.TraceIdentifier;
            return Task.CompletedTask;
        });

        using (LogContext.PushProperty("CorrelationId", context.TraceIdentifier))
            await next(context);
    }

    private static bool EhValido(string valor) =>
        valor.Length is > 0 and <= 128 && valor.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_' or ':' or '.');
}
