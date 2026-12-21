using HikePlanner.Mvvm;

namespace HikePlanner;

public partial class App : Application
{
    public App(IServiceProvider services)
    {
        InitializeComponent();

        ServiceHelper.Initialize(services);
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = new Window(new AppShell())
        {
            Title = "Планировщик походов",
        };

#if WINDOWS
        // На десктопе показываем окно в пропорциях телефона — как в макетах.
        window.Width = 430;
        window.Height = 920;
        window.MinimumWidth = 380;
        window.MinimumHeight = 640;
#endif

        return window;
    }
}

