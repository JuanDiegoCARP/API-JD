using System.Security.Claims;
using Microsoft.AspNetCore.Http;

public static class HttpContextExtensions
{
    public static int GetPropietarioId(this HttpContext httpContext)
    {
        var claim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier);
        return int.Parse(claim.Value);
    }
}