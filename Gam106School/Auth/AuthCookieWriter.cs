using Gam106School.Common;

namespace Gam106School.Auth;

public sealed class AuthCookieWriter(
    IHttpContextAccessor httpContextAccessor,
    IHostEnvironment environment)
{
    public void Write(string token, DateTimeOffset expiresAt) =>
        CurrentContext().Response.Cookies.Append(
            Constants.AuthCookieName,
            token,
            BuildCookieOptions(CurrentContext(), expiresAt));

    public void Delete() =>
        CurrentContext().Response.Cookies.Delete(
            Constants.AuthCookieName,
            BuildCookieOptions(CurrentContext(), expiresAt: null));

    private CookieOptions BuildCookieOptions(HttpContext context, DateTimeOffset? expiresAt) => new()
    {
        HttpOnly = true,
        SameSite = SameSiteMode.Strict,
        Path = "/",
        Expires = expiresAt,
        Secure = !environment.IsDevelopment() || context.Request.IsHttps
    };

    private HttpContext CurrentContext() =>
        httpContextAccessor.HttpContext
        ?? throw new InvalidOperationException("Không có HttpContext trong phạm vi request hiện tại.");
}
