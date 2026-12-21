namespace HikePlanner.Models;

/// <summary>Вариант сложности в шаге 1 создания похода (чип с состоянием выбора).</summary>
public class DifficultyOption : Mvvm.ObservableObject
{
    private bool _isSelected;

    public DifficultyOption(Difficulty value, string title)
    {
        Value = value;
        Title = title;
    }

    public Difficulty Value { get; }

    public string Title { get; }

    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (SetProperty(ref _isSelected, value))
            {
                OnPropertyChanged(nameof(BackgroundColor));
                OnPropertyChanged(nameof(StrokeColor));
                OnPropertyChanged(nameof(TextColor));
                OnPropertyChanged(nameof(StrokeThickness));
            }
        }
    }

    public Color BackgroundColor => IsSelected ? Color.FromArgb("#E4F0E9") : Color.FromArgb("#FFFFFF");

    public Color StrokeColor => IsSelected ? Color.FromArgb("#2E7D4F") : Color.FromArgb("#DCE3DD");

    public Color TextColor => IsSelected ? Color.FromArgb("#256A44") : Color.FromArgb("#5C6B62");

    public double StrokeThickness => 1.4;
}
