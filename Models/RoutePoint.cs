namespace HikePlanner.Models;

/// <summary>Точка на маршруте похода (таймлайн в шаге 2 создания похода).</summary>
public class RoutePoint : Mvvm.ObservableObject
{
    private bool _isLast;
    private bool _isFinish;

    public string Name { get; set; } = string.Empty;

    /// <summary>Подпись под точкой: «0 км», «32 км · набор 900 м».</summary>
    public string Detail { get; set; } = string.Empty;

    public double DistanceKm { get; set; }

    public bool IsFinish
    {
        get => _isFinish;
        set
        {
            if (SetProperty(ref _isFinish, value))
            {
                OnPropertyChanged(nameof(DotColor));
            }
        }
    }

    /// <summary>Последняя точка не рисует соединительную линию вниз.</summary>
    public bool IsLast
    {
        get => _isLast;
        set
        {
            if (SetProperty(ref _isLast, value))
            {
                OnPropertyChanged(nameof(ShowConnector));
            }
        }
    }

    public bool ShowConnector => !IsLast;

    public Color DotColor => IsFinish ? Color.FromArgb("#E8A33D") : Color.FromArgb("#2E7D4F");

    public string DetailLabel => string.IsNullOrWhiteSpace(Detail)
        ? $"{DistanceKm:0} км"
        : Detail;

    /// <summary>Пересчитывает служебные флаги отображения у списка точек.</summary>
    public static void Normalize(IReadOnlyList<RoutePoint> points)
    {
        for (var i = 0; i < points.Count; i++)
        {
            points[i].IsLast = i == points.Count - 1;
            points[i].IsFinish = i == points.Count - 1 && points.Count > 1;
        }
    }
}
