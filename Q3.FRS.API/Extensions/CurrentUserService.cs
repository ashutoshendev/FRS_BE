using System.Security.Claims;
using Q3.FRS.INTERFACE.Application;
using Q3.FRS.UTILITY.Constants;

namespace Q3.FRS.API.Extensions;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string UserId =>
        _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimNames.UserId) ?? string.Empty;

    public string UserName =>
        _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimNames.UserName)
        ?? _httpContextAccessor.HttpContext?.User.Identity?.Name
        ?? string.Empty;

    public bool IsAuthenticated =>
        _httpContextAccessor.HttpContext?.User.Identity?.IsAuthenticated ?? false;

    public IReadOnlyList<string> Roles =>
        _httpContextAccessor.HttpContext?.User.FindAll(ClaimTypes.Role).Select(x => x.Value).ToList()
        ?? [];
}
