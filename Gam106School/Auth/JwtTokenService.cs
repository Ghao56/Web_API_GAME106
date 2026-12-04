using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Gam106School.Common;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Gam106School.Auth;

public sealed class JwtTokenService(IOptions<JwtOptions> options)
{
    public IssuedToken Create(int userId, string role, string code)
    {
        var jwtOptions = options.Value;
        var issuedAt = DateTimeOffset.UtcNow;
        var expiresAt = issuedAt.AddMinutes(jwtOptions.ExpiryMinutes);

        var claims = new[]
        {
            new Claim(Constants.IdClaimType, userId.ToString(CultureInfo.InvariantCulture)),
            new Claim(Constants.RoleClaimType, role),
            new Claim(Constants.CodeClaimType, code),
            new Claim(Constants.TokenIdClaimType, Guid.NewGuid().ToString())
        };

        var signingCredentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Key)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            jwtOptions.Issuer,
            jwtOptions.Audience,
            claims,
            issuedAt.UtcDateTime,
            expiresAt.UtcDateTime,
            signingCredentials);

        return new IssuedToken(new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }
}
