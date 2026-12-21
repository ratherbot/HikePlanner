using System.Windows.Input;
using HikePlanner.Mvvm;
using HikePlanner.Views;

namespace HikePlanner.ViewModels;

/// <summary>Стартовый экран: вход или регистрация.</summary>
public class WelcomeViewModel : BaseViewModel
{
    public WelcomeViewModel()
    {
        GoToLoginCommand = new AsyncRelayCommand(() => Shell.Current.GoToAsync("//login"));
        GoToRegisterCommand = new AsyncRelayCommand(() => Shell.Current.GoToAsync(nameof(RegisterPage)));
    }

    public ICommand GoToLoginCommand { get; }

    public ICommand GoToRegisterCommand { get; }
}
