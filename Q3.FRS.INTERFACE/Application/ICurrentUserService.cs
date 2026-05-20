namespace Q3.FRS.INTERFACE.Application;

public interface ICurrentUserService
{
    string UserId { get; }

    string UserName { get; }

    bool IsAuthenticated { get; }

    IReadOnlyList<string> Roles { get; }
}
