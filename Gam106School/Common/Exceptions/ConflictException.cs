namespace Gam106School.Common.Exceptions;

public sealed class ConflictException(string message) : BusinessException(message)
{
    public override int StatusCode => StatusCodes.Status409Conflict;

    public override string Title => "Dữ liệu bị trùng";
}
