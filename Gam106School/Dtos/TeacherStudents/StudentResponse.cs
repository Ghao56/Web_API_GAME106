namespace Gam106School.Dtos.TeacherStudents;

public sealed record StudentResponse(
    int StudentId,
    string Mssv,
    string FullName,
    DateOnly DateOfBirth,
    string Email);
