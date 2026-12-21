using HikePlanner.Models;

namespace HikePlanner.Services;

/// <summary>Текущая сессия пользователя (в памяти, без сохранения между запусками).</summary>
public class AppSession
{
    public User? CurrentUser { get; private set; }

    public bool IsAuthenticated => CurrentUser is not null;

    public string Name => CurrentUser?.Name ?? string.Empty;

    public string FirstName => CurrentUser?.FirstName ?? "друг";

    public string Email => CurrentUser?.Email ?? string.Empty;

    public string Initials => CurrentUser?.Initials ?? "?";

    public void SignIn(User user) => CurrentUser = user;

    public void SignOut() => CurrentUser = null;
}
