using System.Globalization;
using System.Security.Claims;
using Gam106School.Common;

namespace Gam106School.Auth;

public sealed class CurrentUser(IHttpContextAccessor httpContextAccessor)
{
    public int Id => int.Parse(FindClaim(Constants.IdClaimType), CultureInfo.InvariantCulture);

    public string Role => FindClaim(Constants.RoleClaimType);

    public string Code => FindClaim(Constants.CodeClaimType);

    public string? TokenId => Principal.FindFirstValue(Constants.TokenIdClaimType);

    public DateTimeOffset? ExpiresAt =>
        long.TryParse(
            Principal.FindFirstValue(Constants.ExpiresAtClaimType),
            NumberStyles.Integer,
            CultureInfo.InvariantCulture,
            out var seconds)
            ? DateTimeOffset.FromUnixTimeSeconds(seconds)
            : null;

    private ClaimsPrincipal Principal =>
        httpContextAccessor.HttpContext?.User
        ?? throw new InvalidOperationException("Không có HttpContext trong phạm vi request hiện tại.");

    private string FindClaim(string claimType) =>
        Principal.FindFirstValue(claimType)
        ?? throw new InvalidOperationException($"Token thiếu claim '{claimType}'.");
}
