using System.ComponentModel.DataAnnotations;

namespace Gam106School.Dtos.TeacherStudents;

public sealed record ChangeClassRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Lớp đích không hợp lệ.")]
    public int NewClassId { get; init; }
}
