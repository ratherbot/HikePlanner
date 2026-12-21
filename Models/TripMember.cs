namespace HikePlanner.Models;

/// <summary>Участник команды похода.</summary>
public class TripMember : Mvvm.ObservableObject
{
    private MemberStatus _status;

    public string Name { get; set; } = string.Empty;

    /// <summary>Роль в команде: «Организатор», «Штурман», «Медик», …</summary>
    public string Role { get; set; } = string.Empty;

    public MemberStatus Status
    {
        get => _status;
        set
        {
            if (SetProperty(ref _status, value))
            {
                OnPropertyChanged(nameof(StatusLabel));
                OnPropertyChanged(nameof(StatusBackground));
                OnPropertyChanged(nameof(StatusTextColor));
                OnPropertyChanged(nameof(CanRevoke));
            }
        }
    }

    /// <summary>true — это текущий пользователь (подпись «Организатор · вы»).</summary>
    public bool IsYou { get; set; }

    public string Email { get; set; } = string.Empty;

    /// <summary>Инициалы для круглого аватара: «ИБ».</summary>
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

    public string RoleLabel => IsYou ? $"{Role} · вы" : Role;

    public string StatusLabel => Status == MemberStatus.Confirmed ? "Подтверждён" : "Приглашён";

    public Color StatusBackground => Status == MemberStatus.Confirmed
        ? Color.FromArgb("#E4F0E9")
        : Color.FromArgb("#FDF3E1");

    public Color StatusTextColor => Status == MemberStatus.Confirmed
        ? Color.FromArgb("#256A44")
        : Color.FromArgb("#A9791F");

    /// <summary>Кнопку «отозвать приглашение» показываем только для приглашённых.</summary>
    public bool CanRevoke => Status == MemberStatus.Invited && !IsYou;
}
