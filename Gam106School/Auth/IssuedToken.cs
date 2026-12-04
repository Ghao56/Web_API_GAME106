namespace Gam106School.Auth;

public sealed record IssuedToken(string Token, DateTimeOffset ExpiresAt);
