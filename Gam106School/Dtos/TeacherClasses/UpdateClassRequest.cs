using System.ComponentModel.DataAnnotations;

namespace Gam106School.Dtos.TeacherClasses;

public sealed record UpdateClassRequest
{
    [Required(ErrorMessage = "Tên lớp là bắt buộc.")]
    [StringLength(100, ErrorMessage = "Tên lớp tối đa 100 ký tự.")]
    public string ClassName { get; init; } = string.Empty;
}
