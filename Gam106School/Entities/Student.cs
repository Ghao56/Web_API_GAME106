namespace Gam106School.Entities;

public class Student
{
    public int StudentId { get; set; }

    public string Code { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public DateOnly DateOfBirth { get; set; }

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public int ClassId { get; set; }

    public Class Class { get; set; } = null!;
}
