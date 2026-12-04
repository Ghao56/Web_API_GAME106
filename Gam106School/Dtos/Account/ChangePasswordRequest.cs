using System.ComponentModel.DataAnnotations;

namespace Gam106School.Dtos.Account;

public sealed record ChangePasswordRequest
{
    [Required(ErrorMessage = "Mật khẩu hiện tại là bắt buộc.")]
    public string CurrentPassword { get; init; } = string.Empty;

    [Required(ErrorMessage = "Mật khẩu mới là bắt buộc.")]
    [MinLength(8, ErrorMessage = "Mật khẩu mới phải có ít nhất 8 ký tự.")]
    [RegularExpression(
        @"^(?=.*[A-Za-z])(?=.*\d).+$",
        ErrorMessage = "Mật khẩu mới phải có ít nhất một chữ cái và một chữ số.")]
    public string NewPassword { get; init; } = string.Empty;
}
