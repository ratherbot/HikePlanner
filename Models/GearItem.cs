using HikePlanner.Mvvm;

namespace HikePlanner.Models;

/// <summary>
/// Предмет снаряжения в чек-листе похода.
/// Наследуется от <see cref="ObservableObject"/>, чтобы галочка сразу обновляла UI.
/// </summary>
public class GearItem : ObservableObject
{
    private bool _isPacked;

    public GearItem()
    {
    }

    public GearItem(string name, bool isShared, string carrier = "", bool isPacked = false)
    {
        Name = name;
        IsShared = isShared;
        Carrier = carrier;
        _isPacked = isPacked;
    }

    public string Name { get; set; } = string.Empty;

    /// <summary>true — общественное снаряжение, false — личное.</summary>
    public bool IsShared { get; set; }

    /// <summary>Кто несёт общий предмет (для личных предметов пусто).</summary>
    public string Carrier { get; set; } = string.Empty;

    public bool IsPacked
    {
        get => _isPacked;
        set
        {
            if (SetProperty(ref _isPacked, value))
            {
                OnPropertyChanged(nameof(CheckBackground));
                OnPropertyChanged(nameof(CheckStroke));
                OnPropertyChanged(nameof(CheckStrokeThickness));
                OnPropertyChanged(nameof(CheckMarkVisible));
                OnPropertyChanged(nameof(NameColor));
                OnPropertyChanged(nameof(NameDecorations));
                OnPropertyChanged(nameof(Note));
            }
        }
    }

    /// <summary>Подпись под названием: «Общее · несёт Алексей» / «У каждого свой».</summary>
    public string Note => IsShared
        ? string.IsNullOrWhiteSpace(Carrier) ? "Общее" : $"Общее · несёт {Carrier}"
        : "У каждого свой";

    public Color CheckBackground => IsPacked ? Color.FromArgb("#2E7D4F") : Color.FromArgb("#FFFFFF");

    public Color CheckStroke => Color.FromArgb("#DCE3DD");

    public double CheckStrokeThickness => IsPacked ? 0 : 1.8;

    public bool CheckMarkVisible => IsPacked;

    public Color NameColor => IsPacked ? Color.FromArgb("#5C6B62") : Color.FromArgb("#1C2620");

    public TextDecorations NameDecorations => IsPacked ? TextDecorations.Strikethrough : TextDecorations.None;
}
