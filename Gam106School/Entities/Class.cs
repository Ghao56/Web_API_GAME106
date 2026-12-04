namespace Gam106School.Entities;

public class Class
{
    public int ClassId { get; set; }

    public string ClassCode { get; set; } = string.Empty;

    public string ClassName { get; set; } = string.Empty;

    public int TeacherId { get; set; }

    public Teacher Teacher { get; set; } = null!;

    public ICollection<Student> Students { get; set; } = [];
}
