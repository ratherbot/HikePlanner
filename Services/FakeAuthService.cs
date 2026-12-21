using HikePlanner.Models;

namespace HikePlanner.Services;

/// <summary>Результат входа/регистрации.</summary>
public class AuthResult
{
    private AuthResult()
    {
    }

    public bool Success { get; private init; }

    public string? ErrorMessage { get; private init; }

    public User? User { get; private init; }

    public static AuthResult Ok(User user) => new() { Success = true, User = user };

    public static AuthResult Fail(string message) => new() { Success = false, ErrorMessage = message };
}

/// <summary>
/// Фейковый сервис авторизации: аккаунты хранятся в памяти,
/// пароли сравниваются «как есть» — это прототип на фейках, а не продакшн.
/// </summary>
public class FakeAuthService
{
    public const string DemoEmail = "lisbycuny98@outlook.com";
    public const string DemoPassword = "pohod123";

    private readonly List<(User User, string Password)> _accounts = new()
    {
        (new User { Name = "Пользователь Пользователь", Email = DemoEmail }, DemoPassword),
    };

    public async Task<AuthResult> SignInAsync(string email, string password)
    {
        await Task.Delay(350);

        var normalized = (email ?? string.Empty).Trim().ToLowerInvariant();
        var account = _accounts.FirstOrDefault(a => a.User.Email == normalized);

        if (account.User is null || account.Password != password)
        {
            return AuthResult.Fail("Неверный email или пароль");
        }

        return AuthResult.Ok(account.User);
    }

    public async Task<AuthResult> RegisterAsync(string name, string email, string password)
    {
        await Task.Delay(450);

        var normalized = (email ?? string.Empty).Trim().ToLowerInvariant();
        if (_accounts.Any(a => a.User.Email == normalized))
        {
            return AuthResult.Fail("Аккаунт с таким email уже существует");
        }

        var user = new User { Name = (name ?? string.Empty).Trim(), Email = normalized };
        _accounts.Add((user, password ?? string.Empty));
        return AuthResult.Ok(user);
    }
}
