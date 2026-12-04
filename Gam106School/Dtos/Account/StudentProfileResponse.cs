namespace Gam106School.Dtos.Account;

public sealed record StudentProfileResponse(
    string Mssv,
    string FullName,
    DateOnly DateOfBirth,
    string Email,
    string ClassCode,
    string ClassName) : MeResponse;
