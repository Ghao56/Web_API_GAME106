namespace Gam106School.Dtos.Students;

public sealed record StudentClassResponse(
    string ClassCode,
    string ClassName,
    string Msgv,
    string FullName,
    string Email);
