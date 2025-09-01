using System;
using Microsoft.AspNetCore.Http;
using TaskLists.Application.TaskLists;

namespace TaskLists.Api.Support;

public class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _http;

    public CurrentUser(IHttpContextAccessor http)
    {
        _http = http;
    }

    public Guid UserId
    {
        get
        {
            var ctx = _http.HttpContext ?? throw new InvalidOperationException("No HttpContext");

            if (!ctx.Request.Headers.TryGetValue("UserId", out var vals))
                throw new InvalidOperationException("Missing UserId header.");

            if (!Guid.TryParse(vals.ToString(), out var id))
                throw new InvalidOperationException("Invalid UserId header value.");

            return id;
        }
    }
}
