namespace Gam106School.Dtos.Auth;

public sealed record LoginResponse(string Role, string Code, string FullName);
