using System.ComponentModel.DataAnnotations;

namespace Gam106School.Dtos.TeacherClasses;

public sealed record CreateClassRequest
{
    [Required(ErrorMessage = "Mã lớp là bắt buộc.")]
    [StringLength(20, ErrorMessage = "Mã lớp tối đa 20 ký tự.")]
    public string ClassCode { get; init; } = string.Empty;

    [Required(ErrorMessage = "Tên lớp là bắt buộc.")]
    [StringLength(100, ErrorMessage = "Tên lớp tối đa 100 ký tự.")]
    public string ClassName { get; init; } = string.Empty;
}
