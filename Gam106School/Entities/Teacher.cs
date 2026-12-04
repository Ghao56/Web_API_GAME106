namespace Gam106School.Entities;

public class Teacher
{
    public int TeacherId { get; set; }

    public string Code { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public ICollection<Class> Classes { get; set; } = [];
}
