namespace Gam106School.Common.Exceptions;

public sealed class BadRequestException(string message) : BusinessException(message)
{
    public override int StatusCode => StatusCodes.Status400BadRequest;

    public override string Title => "Yêu cầu không hợp lệ";
}
