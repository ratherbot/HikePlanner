namespace HikePlanner.Mvvm;

/// <summary>База для всех ViewModel: состояние загрузки и хуки жизненного цикла страницы.</summary>
public abstract class BaseViewModel : ObservableObject
{
    private bool _isBusy;

    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }

    public virtual void OnAppearing()
    {
    }

    public virtual void OnDisappearing()
    {
    }
}
