using HikePlanner.Views;

namespace HikePlanner;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Экраны, которые открываются поверх корневых разделов (push-навигация).
        Routing.RegisterRoute(nameof(RegisterPage), typeof(RegisterPage));
        Routing.RegisterRoute(nameof(TripDetailsPage), typeof(TripDetailsPage));
        Routing.RegisterRoute(nameof(GearPage), typeof(GearPage));
        Routing.RegisterRoute(nameof(MembersPage), typeof(MembersPage));
        Routing.RegisterRoute(nameof(SuccessPage), typeof(SuccessPage));
    }
}
