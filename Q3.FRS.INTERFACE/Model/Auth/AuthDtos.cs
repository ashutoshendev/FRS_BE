namespace Q3.FRS.INTERFACE.Model.Auth;

public class LoginRequestDto
{
    public string UserNameOrEmail { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;
}

public class RegisterUserRequestDto
{
    public string UserName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public IList<string> Roles { get; set; } = [];
}

public class AuthResponseDto
{
    public Guid UserId { get; set; }

    public string UserName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string AccessToken { get; set; } = string.Empty;

    public DateTime ExpiresOnUtc { get; set; }

    public IReadOnlyList<string> Roles { get; set; } = [];
}
