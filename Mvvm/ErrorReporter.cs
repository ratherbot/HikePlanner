using System.Diagnostics;

namespace HikePlanner.Mvvm;

/// <summary>Единая точка показа ошибок: чтобы фейковый бэкенд «падал» красиво.</summary>
public static class ErrorReporter
{
    public static async Task ReportAsync(Exception exception)
    {
        Debug.WriteLine(exception);

        var page = Application.Current?.MainPage;
        if (page is null)
        {
            return;
        }

        await page.DisplayAlert("Что-то пошло не так", exception.Message, "Понятно");
    }
}
