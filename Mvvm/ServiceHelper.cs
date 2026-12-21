using Microsoft.Extensions.DependencyInjection;

namespace HikePlanner.Mvvm;

/// <summary>
/// Доступ к DI-контейнеру из страниц, которые создаются Shell-навигацией.
/// </summary>
public static class ServiceHelper
{
    private static IServiceProvider? _services;

    public static void Initialize(IServiceProvider services) => _services = services;

    public static T GetService<T>()
        where T : notnull
    {
        if (_services is null)
        {
            throw new InvalidOperationException("ServiceHelper не инициализирован: вызовите Initialize из App.");
        }

        return _services.GetRequiredService<T>();
    }
}
