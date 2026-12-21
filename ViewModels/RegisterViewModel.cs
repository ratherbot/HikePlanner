using System.Windows.Input;
using HikePlanner.Mvvm;
using HikePlanner.Services;

namespace HikePlanner.ViewModels;

/// <summary>Экран регистрации с проверкой пароля и подтверждения.</summary>
public class RegisterViewModel : BaseViewModel
{
    private readonly FakeAuthService _auth;
    private readonly AppSession _session;

    private string _name = string.Empty;
    private string _email = string.Empty;
    private string _password = string.Empty;
    private string _confirmPassword = string.Empty;
    private string _nameError = string.Empty;
    private string _emailError = string.Empty;
    private string _passwordError = string.Empty;
    private string _confirmError = string.Empty;
    private string _formError = string.Empty;

    public RegisterViewModel(FakeAuthService auth, AppSession session)
    {
        _auth = auth;
        _session = session;

        CreateAccountCommand = new AsyncRelayCommand(CreateAccountAsync);
        BackCommand = new AsyncRelayCommand(() => Shell.Current.GoToAsync(".."));
    }

    public ICommand CreateAccountCommand { get; }

    public ICommand BackCommand { get; }

    public string Name
    {
        get => _name;
        set
        {
            if (SetProperty(ref _name, value))
            {
                NameError = string.Empty;
            }
        }
    }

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
                OnPropertyChanged(nameof(IsPasswordWeak));
            }
        }
    }

    public string ConfirmPassword
    {
        get => _confirmPassword;
        set
        {
            if (SetProperty(ref _confirmPassword, value))
            {
                ConfirmError = string.Empty;
            }
        }
    }

    public string NameError
    {
        get => _nameError;
        set => SetProperty(ref _nameError, value);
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

    public string ConfirmError
    {
        get => _confirmError;
        set => SetProperty(ref _confirmError, value);
    }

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

    /// <summary>В подсказке под формой подсвечиваем «Слабый пароль», как в макете.</summary>
    public bool IsPasswordWeak => !string.IsNullOrEmpty(Password) && ValidationRules.PasswordError(Password) is not null;

    public string PasswordHint => "Пароль: минимум 8 символов, буквы и цифры";

    private async Task CreateAccountAsync()
    {
        NameError = string.Empty;
        EmailError = string.Empty;
        PasswordError = string.Empty;
        ConfirmError = string.Empty;
        FormError = string.Empty;

        var hasError = false;

        if (string.IsNullOrWhiteSpace(Name))
        {
            NameError = "Как вас зовут?";
            hasError = true;
        }

        if (!ValidationRules.IsValidEmail(Email))
        {
            EmailError = "Введите корректный email";
            hasError = true;
        }

        var passwordError = ValidationRules.PasswordError(Password);
        if (passwordError is not null)
        {
            PasswordError = passwordError == "Пароль: минимум 8 символов" ? "Слабый пароль" : passwordError;
            hasError = true;
        }

        if (Password != ConfirmPassword)
        {
            ConfirmError = "Пароли не совпадают";
            hasError = true;
        }

        if (hasError)
        {
            return;
        }

        IsBusy = true;
        try
        {
            var result = await _auth.RegisterAsync(Name, Email, Password);
            if (!result.Success || result.User is null)
            {
                FormError = result.ErrorMessage ?? "Не удалось создать аккаунт";
                return;
            }

            _session.SignIn(result.User);
            await Shell.Current.GoToAsync("//trips");
        }
        finally
        {
            IsBusy = false;
        }
    }
}
