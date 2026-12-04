using System.ComponentModel.DataAnnotations;

namespace Gam106School.Dtos.Auth;

public sealed record LoginRequest
{
    [Required(ErrorMessage = "Tên đăng nhập là bắt buộc.")]
    public string Username { get; init; } = string.Empty;

    [Required(ErrorMessage = "Mật khẩu là bắt buộc.")]
    public string Password { get; init; } = string.Empty;
}
