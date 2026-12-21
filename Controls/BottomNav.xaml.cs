namespace HikePlanner.Controls;

/// <summary>Активный раздел нижней навигации.</summary>
public enum BottomTab
{
    Trips,
    Create,
    Profile,
}

/// <summary>Кастомный нижний бар: три раздела, активный подсвечивается зелёным.</summary>
public partial class BottomNav : ContentView
{
    private static readonly Color ActiveColor = Color.FromArgb("#2E7D4F");
    private static readonly Color InactiveColor = Color.FromArgb("#5C6B62");

    public static readonly BindableProperty ActiveTabProperty = BindableProperty.Create(
        nameof(ActiveTab), typeof(BottomTab), typeof(BottomNav), BottomTab.Trips,
        propertyChanged: (b, _, _) => ((BottomNav)b).UpdateColors());

    public BottomNav()
    {
        InitializeComponent();
        UpdateColors();
    }

    public BottomTab ActiveTab
    {
        get => (BottomTab)GetValue(ActiveTabProperty);
        set => SetValue(ActiveTabProperty, value);
    }

    private void UpdateColors()
    {
        if (TripsIcon is null)
        {
            return;
        }

        Apply(TripsIcon, TripsLabel, ActiveTab == BottomTab.Trips);
        Apply(CreateIcon, CreateLabel, ActiveTab == BottomTab.Create);
        Apply(ProfileIcon, ProfileLabel, ActiveTab == BottomTab.Profile);
    }

    private static void Apply(Microsoft.Maui.Controls.Shapes.Path icon, Label label, bool isActive)
    {
        var color = isActive ? ActiveColor : InactiveColor;
        icon.Stroke = new SolidColorBrush(color);
        label.TextColor = color;
        label.FontFamily = isActive ? "OpenSansSemibold" : "OpenSansRegular";
    }

    private async void OnTripsTapped(object? sender, TappedEventArgs e)
    {
        if (ActiveTab != BottomTab.Trips)
        {
            await Shell.Current.GoToAsync("//trips");
        }
    }

    private async void OnCreateTapped(object? sender, TappedEventArgs e)
    {
        if (ActiveTab != BottomTab.Create)
        {
            await Shell.Current.GoToAsync("//create");
        }
    }

    private async void OnProfileTapped(object? sender, TappedEventArgs e)
    {
        if (ActiveTab != BottomTab.Profile)
        {
            await Shell.Current.GoToAsync("//profile");
        }
    }
}
