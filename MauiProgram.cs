using System.Globalization;
using HikePlanner.Handlers;
using HikePlanner.Services;
using HikePlanner.ViewModels;
using Microsoft.Extensions.Logging;

namespace HikePlanner;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        // Приложение русскоязычное: даты и числа форматируются по ru-RU.
        var culture = new CultureInfo("ru-RU");
        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;

        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Сервисы (все данные — фейковые, хранятся в памяти)
        builder.Services.AddSingleton<AppSession>();
        builder.Services.AddSingleton<FakeAuthService>();
        builder.Services.AddSingleton<TripStore>();

        // ViewModel'и
        builder.Services.AddTransient<WelcomeViewModel>();
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<RegisterViewModel>();
        builder.Services.AddTransient<TripsViewModel>();
        builder.Services.AddTransient<TripDetailsViewModel>();
        builder.Services.AddTransient<GearViewModel>();
        builder.Services.AddTransient<MembersViewModel>();
        builder.Services.AddTransient<CreateTripViewModel>();
        builder.Services.AddTransient<SuccessViewModel>();
        builder.Services.AddTransient<ProfileViewModel>();

        BorderlessControls.Register();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}

