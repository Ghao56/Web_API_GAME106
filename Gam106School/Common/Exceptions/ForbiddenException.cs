namespace Gam106School.Common.Exceptions;

public sealed class ForbiddenException(string message) : BusinessException(message)
{
    public override int StatusCode => StatusCodes.Status403Forbidden;

    public override string Title => "Không có quyền truy cập";
}
