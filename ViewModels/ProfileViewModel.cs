using System.Windows.Input;
using HikePlanner.Mvvm;
using HikePlanner.Services;

namespace HikePlanner.ViewModels;

/// <summary>Профиль: данные пользователя, настройки, демо-режим и выход.</summary>
public class ProfileViewModel : BaseViewModel
{
    private readonly AppSession _session;
    private readonly TripStore _store;

    public ProfileViewModel(AppSession session, TripStore store)
    {
        _session = session;
        _store = store;

        SettingsCommand = new AsyncRelayCommand(ShowSettingAsync);
        LogoutCommand = new AsyncRelayCommand(LogoutAsync);
    }

    public ICommand SettingsCommand { get; }

    public ICommand LogoutCommand { get; }

    public string Name => _session.Name;

    public string Email => _session.Email;

    public string Initials => _session.Initials;

    public string StatsLabel => _store.StatsLabel;

    public string VersionLabel => "0.9.1 (фейки)";

    /// <summary>Демонстрация пустого состояния: временно скрывает все походы.</summary>
    public bool EmptyDemo
    {
        get => _store.IsEmptyDemoEnabled;
        set
        {
            _store.SetEmptyDemo(value);
            OnPropertyChanged();
            OnPropertyChanged(nameof(StatsLabel));
        }
    }

    public override void OnAppearing()
    {
        OnPropertyChanged(nameof(Name));
        OnPropertyChanged(nameof(Email));
        OnPropertyChanged(nameof(Initials));
        OnPropertyChanged(nameof(StatsLabel));
        OnPropertyChanged(nameof(EmptyDemo));
    }

    private async Task ShowSettingAsync(object? parameter)
    {
        var title = parameter as string ?? "Настройка";
        await Shell.Current.DisplayAlert(
            title,
            "Раздел появится в следующей версии. В прототипе доступны только экраны из макета.",
            "Понятно");
    }

    private async Task LogoutAsync()
    {
        var confirm = await Shell.Current.DisplayAlert(
            "Выйти из аккаунта?",
            "Походы сохранятся в фейковом хранилище до перезапуска приложения.",
            "Выйти",
            "Остаться");

        if (!confirm)
        {
            return;
        }

        _session.SignOut();
        await Shell.Current.GoToAsync("//welcome");
    }
}
