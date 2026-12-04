namespace Gam106School.Common.Exceptions;

public sealed class NotFoundException(string message) : BusinessException(message)
{
    public override int StatusCode => StatusCodes.Status404NotFound;

    public override string Title => "Không tìm thấy tài nguyên";
}
