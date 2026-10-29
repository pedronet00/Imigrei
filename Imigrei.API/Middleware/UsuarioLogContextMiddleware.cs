using Imigrei.Application.Interfaces;
using Serilog.Context;

namespace Imigrei.API.Middleware;

/// <summary>
/// Inclui o UsuarioId nos logs da requisição autenticada (permite filtrar por usuário no Grafana).
/// Precisa vir depois de UseAuthentication.
/// </summary>
public sealed class UsuarioLogContextMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, ICurrentUser currentUser)
    {
        using (LogContext.PushProperty("UsuarioId", currentUser.Id))
            await next(context);
    }
}
