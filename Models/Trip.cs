namespace HikePlanner.Models;

/// <summary>
/// Модель похода. Все «производные» свойства (готовность, подписи, цвета)
/// пересчитываются через <see cref="NotifyChanged"/> после изменения данных.
/// </summary>
public class Trip : Mvvm.ObservableObject
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");

    public string Title { get; set; } = string.Empty;

    /// <summary>Район: «Алтай, Катунский хребет».</summary>
    public string Place { get; set; } = string.Empty;

    public DateTime StartDate { get; set; } = DateTime.Today;

    public DateTime EndDate { get; set; } = DateTime.Today;

    public Difficulty Difficulty { get; set; } = Difficulty.Medium;

    public double DistanceKm { get; set; }

    public bool NotifyOnReadiness { get; set; } = true;

    public bool IsOpen { get; set; }

    public List<RoutePoint> Route { get; set; } = new();

    public List<GearItem> Gear { get; set; } = new();

    public List<TripMember> Members { get; set; } = new();

    // ===== Статус =====

    public TripStatus Status
    {
        get
        {
            if (EndDate.Date < DateTime.Today)
            {
                return TripStatus.Done;
            }

            return (StartDate.Date - DateTime.Today).TotalDays <= 30 ? TripStatus.Soon : TripStatus.Planned;
        }
    }

    public string StatusLabel => Status switch
    {
        TripStatus.Soon => "Скоро",
        TripStatus.Done => "Завершён",
        _ => "Планируется",
    };

    public Color StatusBackground => Status switch
    {
        TripStatus.Soon => Color.FromArgb("#E4F0E9"),
        TripStatus.Done => Color.FromArgb("#EEF1EE"),
        _ => Color.FromArgb("#EEF1EE"),
    };

    public Color StatusTextColor => Status switch
    {
        TripStatus.Soon => Color.FromArgb("#256A44"),
        _ => Color.FromArgb("#5C6B62"),
    };

    public string DatesLabel => DateRangeFormatter.Format(StartDate, EndDate);

    public string DifficultyLabel => Difficulty switch
    {
        Difficulty.Easy => "лёгкая сложность",
        Difficulty.Hard => "высокая сложность",
        _ => "средняя сложность",
    };

    /// <summary>«Алтай, Катунский хребет · 68 км · средняя сложность».</summary>
    public string PlaceLine => DistanceKm > 0
        ? $"{Place} · {DistanceKm:0} км · {DifficultyLabel}"
        : $"{Place} · {DifficultyLabel}";

    public string DifficultyChipLabel => Difficulty switch
    {
        Difficulty.Easy => "Лёгкий",
        Difficulty.Hard => "Сложный",
        _ => "Средний",
    };

    // ===== Готовность =====

    public int PackedCount => Gear.Count(g => g.IsPacked);

    public int GearCount => Gear.Count;

    public double Readiness => GearCount == 0 ? 0 : (double)PackedCount / GearCount;

    public int ReadinessPercent => (int)Math.Round(Readiness * 100);

    public string ReadinessLabel => $"Готовность {ReadinessPercent}%";

    public string GearSummary => $"Собрано {PackedCount} из {GearCount}";

    public string GearPercentLabel => $"{ReadinessPercent}%";

    public string GearDetail => GearCount == 0
        ? "чек-лист пуст"
        : $"{PackedCount} из {GearCount} {Ru.Plural(GearCount, "предмета", "предметов", "предметов")} собрано";

    // ===== Команда =====

    public int ConfirmedCount => Members.Count(m => m.Status == MemberStatus.Confirmed);

    public string ParticipantsLabel => $"{Members.Count} {Ru.Plural(Members.Count, "участник", "участника", "участников")}";

    public string MembersDetail => Members.Count == 0
        ? "команда пока не собрана"
        : $"{Members.Count} {Ru.Plural(Members.Count, "человек", "человека", "человек")} · {ConfirmedCount} подтвердили";

    // ===== Маршрут =====

    public string RouteSummary => Route.Count == 0
        ? "Маршрут ещё не задан"
        : $"{Route.Count} {Ru.Plural(Route.Count, "точка", "точки", "точек")} · {Route[0].Name} — {Route[^1].Name}";

    public bool HasGear => Gear.Count > 0;

    /// <summary>Обновляет все привязки карточки похода.</summary>
    public void NotifyChanged() => OnPropertyChanged(string.Empty);
}
