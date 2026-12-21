using System.Windows.Input;

namespace HikePlanner.Controls;

/// <summary>Универсальная строка настроек для экрана профиля.</summary>
public partial class SettingsRow : ContentView
{
    public static readonly BindableProperty TitleProperty = BindableProperty.Create(
        nameof(Title), typeof(string), typeof(SettingsRow), string.Empty);

    public static readonly BindableProperty SubtitleProperty = BindableProperty.Create(
        nameof(Subtitle), typeof(string), typeof(SettingsRow), string.Empty,
        propertyChanged: (b, _, _) => ((SettingsRow)b).OnPropertyChanged(nameof(HasSubtitle)));

    public static readonly BindableProperty ValueProperty = BindableProperty.Create(
        nameof(Value), typeof(string), typeof(SettingsRow), string.Empty,
        propertyChanged: (b, _, _) => ((SettingsRow)b).OnPropertyChanged(nameof(HasValue)));

    public static readonly BindableProperty IsDestructiveProperty = BindableProperty.Create(
        nameof(IsDestructive), typeof(bool), typeof(SettingsRow), false,
        propertyChanged: (b, _, _) => ((SettingsRow)b).OnPropertyChanged(nameof(TitleColor)));

    public static readonly BindableProperty ShowSwitchProperty = BindableProperty.Create(
        nameof(ShowSwitch), typeof(bool), typeof(SettingsRow), false,
        propertyChanged: (b, _, _) => ((SettingsRow)b).OnPropertyChanged(nameof(ShowChevron)));

    public static readonly BindableProperty IsToggledProperty = BindableProperty.Create(
        nameof(IsToggled), typeof(bool), typeof(SettingsRow), false, BindingMode.TwoWay);

    public static readonly BindableProperty CommandProperty = BindableProperty.Create(
        nameof(Command), typeof(ICommand), typeof(SettingsRow), null);

    public static readonly BindableProperty CommandParameterProperty = BindableProperty.Create(
        nameof(CommandParameter), typeof(object), typeof(SettingsRow), null);

    public SettingsRow()
    {
        InitializeComponent();
    }

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string Subtitle
    {
        get => (string)GetValue(SubtitleProperty);
        set => SetValue(SubtitleProperty, value);
    }

    public string Value
    {
        get => (string)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public bool IsDestructive
    {
        get => (bool)GetValue(IsDestructiveProperty);
        set => SetValue(IsDestructiveProperty, value);
    }

    public bool ShowSwitch
    {
        get => (bool)GetValue(ShowSwitchProperty);
        set => SetValue(ShowSwitchProperty, value);
    }

    public bool IsToggled
    {
        get => (bool)GetValue(IsToggledProperty);
        set => SetValue(IsToggledProperty, value);
    }

    public ICommand? Command
    {
        get => (ICommand?)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    public object? CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    public bool HasSubtitle => !string.IsNullOrWhiteSpace(Subtitle);

    public bool HasValue => !string.IsNullOrWhiteSpace(Value);

    public bool ShowChevron => !ShowSwitch;

    public Color TitleColor => IsDestructive ? Color.FromArgb("#C94B3C") : Color.FromArgb("#1C2620");
}
