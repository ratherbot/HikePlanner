namespace HikePlanner.Services;

/// <summary>Правила проверки полей формы (используются на экранах входа и регистрации).</summary>
public static class ValidationRules
{
    public static bool IsValidEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return false;
        }

        var at = email.IndexOf('@');
        return at > 0 && email.IndexOf('.', at) > at + 1 && !email.EndsWith('.');
    }

    /// <summary>Возвращает текст ошибки для пароля или null, если пароль подходит.</summary>
    public static string? PasswordError(string? password)
    {
        if (string.IsNullOrEmpty(password))
        {
            return "Введите пароль";
        }

        if (password.Length < 8)
        {
            return "Пароль: минимум 8 символов";
        }

        var hasLetter = password.Any(char.IsLetter);
        var hasDigit = password.Any(char.IsDigit);
        return hasLetter && hasDigit ? null : "Пароль должен содержать буквы и цифры";
    }
}
