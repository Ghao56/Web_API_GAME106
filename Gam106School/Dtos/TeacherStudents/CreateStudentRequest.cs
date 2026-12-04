using System.ComponentModel.DataAnnotations;
using Gam106School.Common.Validation;

namespace Gam106School.Dtos.TeacherStudents;

public sealed record CreateStudentRequest
{
    [Required(ErrorMessage = "MSSV là bắt buộc.")]
    [StringLength(10, ErrorMessage = "MSSV tối đa 10 ký tự.")]
    public string Mssv { get; init; } = string.Empty;

    [Required(ErrorMessage = "Họ tên là bắt buộc.")]
    [StringLength(100, ErrorMessage = "Họ tên tối đa 100 ký tự.")]
    public string FullName { get; init; } = string.Empty;

    [NotInFutureDate(ErrorMessage = "Ngày sinh không hợp lệ hoặc ở tương lai.")]
    public DateOnly DateOfBirth { get; init; }

    [Required(ErrorMessage = "Email là bắt buộc.")]
    [EmailAddress(ErrorMessage = "Email không đúng định dạng.")]
    [StringLength(100, ErrorMessage = "Email tối đa 100 ký tự.")]
    public string Email { get; init; } = string.Empty;
}
