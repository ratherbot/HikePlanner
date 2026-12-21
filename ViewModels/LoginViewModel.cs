using System.Windows.Input;
using HikePlanner.Mvvm;
using HikePlanner.Services;
using HikePlanner.Views;

namespace HikePlanner.ViewModels;

/// <summary>Экран входа. Демо-аккаунт: lisbycuny98@outlook.com / pohod123.</summary>
public class LoginViewModel : BaseViewModel
{
    private readonly FakeAuthService _auth;
    private readonly AppSession _session;

    private string _email = FakeAuthService.DemoEmail;
    private string _password = string.Empty;
    private string _emailError = string.Empty;
    private string _passwordError = string.Empty;
    private string _formError = string.Empty;

    public LoginViewModel(FakeAuthService auth, AppSession session)
    {
        _auth = auth;
        _session = session;

        SignInCommand = new AsyncRelayCommand(SignInAsync);
        ForgotPasswordCommand = new AsyncRelayCommand(ForgotPasswordAsync);
        GoogleCommand = new AsyncRelayCommand(GoogleAsync);
        GoToRegisterCommand = new AsyncRelayCommand(() => Shell.Current.GoToAsync(nameof(RegisterPage)));
    }

    public ICommand SignInCommand { get; }

    public ICommand ForgotPasswordCommand { get; }

    public ICommand GoogleCommand { get; }

    public ICommand GoToRegisterCommand { get; }

    public string Email
    {
        get => _email;
        set
        {
            if (SetProperty(ref _email, value))
            {
                EmailError = string.Empty;
                FormError = string.Empty;
            }
        }
    }

    public string Password
    {
        get => _password;
        set
        {
            if (SetProperty(ref _password, value))
            {
                PasswordError = string.Empty;
                FormError = string.Empty;
            }
        }
    }

    public string EmailError
    {
        get => _emailError;
        set => SetProperty(ref _emailError, value);
    }

    public string PasswordError
    {
        get => _passwordError;
        set => SetProperty(ref _passwordError, value);
    }

    /// <summary>Баннер ошибки над формой («Неверный email или пароль»).</summary>
    public string FormError
    {
        get => _formError;
        set
        {
            if (SetProperty(ref _formError, value))
            {
                OnPropertyChanged(nameof(HasFormError));
            }
        }
    }

    public bool HasFormError => !string.IsNullOrWhiteSpace(FormError);

    public string DemoHint => $"Демо-доступ: {FakeAuthService.DemoEmail} · пароль {FakeAuthService.DemoPassword}";

    public void ResetErrors()
    {
        EmailError = string.Empty;
        PasswordError = string.Empty;
        FormError = string.Empty;
    }

    private async Task SignInAsync()
    {
        ResetErrors();

        var hasError = false;
        if (!ValidationRules.IsValidEmail(Email))
        {
            EmailError = "Введите корректный email";
            hasError = true;
        }

        if (string.IsNullOrWhiteSpace(Password))
        {
            PasswordError = "Введите пароль";
            hasError = true;
        }

        if (hasError)
        {
            return;
        }

        IsBusy = true;
        try
        {
            var result = await _auth.SignInAsync(Email, Password);
            if (!result.Success || result.User is null)
            {
                FormError = result.ErrorMessage ?? "Не удалось войти";
                PasswordError = "Проверьте пароль и попробуйте ещё раз";
                return;
            }

            _session.SignIn(result.User);
            Password = string.Empty;
            await Shell.Current.GoToAsync("//trips");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task ForgotPasswordAsync()
    {
        var email = string.IsNullOrWhiteSpace(Email) ? "вашу почту" : Email;
        await Shell.Current.DisplayAlert(
            "Восстановление пароля",
            $"Ссылка для сброса пароля отправлена на {email}. В прототипе письмо не отправляется.",
            "Понятно");
    }

    private async Task GoogleAsync()
    {
        await Shell.Current.DisplayAlert(
            "Google-вход",
            "В прототипе внешний провайдер не подключён: используйте демо-аккаунт.",
            "Понятно");
    }
}
