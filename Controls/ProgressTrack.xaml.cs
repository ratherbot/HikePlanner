namespace HikePlanner.Controls;

/// <summary>Полоса прогресса из макетов (готовность похода, чек-лист снаряжения).</summary>
public partial class ProgressTrack : ContentView
{
    public static readonly BindableProperty ValueProperty = BindableProperty.Create(
        nameof(Value),
        typeof(double),
        typeof(ProgressTrack),
        0d,
        propertyChanged: OnValueChanged);

    public ProgressTrack()
    {
        InitializeComponent();
        Update();
    }

    /// <summary>Значение от 0 до 1.</summary>
    public double Value
    {
        get => (double)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    private static void OnValueChanged(BindableObject bindable, object oldValue, object newValue)
        => ((ProgressTrack)bindable).Update();

    private void Update()
    {
        if (Track is null)
        {
            return;
        }

        var value = Math.Clamp(Value, 0d, 1d);
        Track.ColumnDefinitions[0].Width = new GridLength(value, GridUnitType.Star);
        Track.ColumnDefinitions[1].Width = new GridLength(1 - value, GridUnitType.Star);
        Fill.IsVisible = value > 0.001;
    }
}
