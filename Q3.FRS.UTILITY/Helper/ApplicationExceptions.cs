namespace Q3.FRS.UTILITY.Helper;

public abstract class AppException : Exception
{
    protected AppException(string message)
        : base(message)
    {
    }
}

public sealed class NotFoundException : AppException
{
    public NotFoundException(string message)
        : base(message)
    {
    }
}

public sealed class ConflictException : AppException
{
    public ConflictException(string message)
        : base(message)
    {
    }
}

public sealed class UnauthorizedAppException : AppException
{
    public UnauthorizedAppException(string message)
        : base(message)
    {
    }
}
