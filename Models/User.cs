namespace HikePlanner.Models;

/// <summary>Пользователь приложения (в прототипе — фейковый аккаунт).</summary>
public class User
{
    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string FirstName
    {
        get
        {
            var parts = Name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return parts.Length > 0 ? parts[0] : Name;
        }
    }

    public string Initials
    {
        get
        {
            var parts = Name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0)
            {
                return "?";
            }

            var first = char.ToUpperInvariant(parts[0][0]);
            return parts.Length > 1 ? string.Concat(first, char.ToUpperInvariant(parts[1][0])) : first.ToString();
        }
    }
}
