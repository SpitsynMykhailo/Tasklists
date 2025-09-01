using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using TaskLists.Application.Common.Exceptions;

namespace TaskLists.Api.Support;

public class ExceptionHandlingMiddleware : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (NotFoundException ex)
        {
            await WriteEx(context, (int)HttpStatusCode.NotFound, ex.Message);
        }
        catch (ForbiddenException ex)
        {
            await WriteEx(context, (int)HttpStatusCode.Forbidden, ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            await WriteEx(context, (int)HttpStatusCode.BadRequest, ex.Message);
        }
        catch (Exception)
        {
            await WriteEx(context, (int)HttpStatusCode.InternalServerError, "Unexpected error.");
        }
    }

    private static Task WriteEx(HttpContext ctx, int status, string detail)
    {
        ctx.Response.ContentType = "application/problem+json";
        ctx.Response.StatusCode = status;
        var ex = new
        {
            type = "about:blank",
            title = StatusCodes.Status500InternalServerError == status ? "Server Error" : "Error",
            status,
            detail
        };
        return ctx.Response.WriteAsync(JsonSerializer.Serialize(ex));
    }
}
