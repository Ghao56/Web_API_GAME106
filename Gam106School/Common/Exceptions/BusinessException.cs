namespace Gam106School.Common.Exceptions;

public abstract class BusinessException(string message) : Exception(message)
{
    public abstract int StatusCode { get; }

    public abstract string Title { get; }
}
