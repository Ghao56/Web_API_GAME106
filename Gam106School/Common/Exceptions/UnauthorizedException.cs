namespace Gam106School.Common.Exceptions;

public sealed class UnauthorizedException(string message) : BusinessException(message)
{
    public override int StatusCode => StatusCodes.Status401Unauthorized;

    public override string Title => "Đăng nhập thất bại";
}
