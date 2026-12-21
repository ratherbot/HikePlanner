using System.Collections.ObjectModel;
using System.Windows.Input;
using HikePlanner.Mvvm;
using HikePlanner.Models;
using HikePlanner.Services;
using HikePlanner.Views;

namespace HikePlanner.ViewModels;

/// <summary>Список «Мои походы»: карточки походов и пустое состояние.</summary>
public class TripsViewModel : BaseViewModel
{
    private readonly TripStore _store;
    private readonly AppSession _session;

    public TripsViewModel(TripStore store, AppSession session)
    {
        _store = store;
        _session = session;

        OpenTripCommand = new AsyncRelayCommand(parameter => OpenTripAsync(parameter as Trip));
        CreateTripCommand = new AsyncRelayCommand(CreateTripAsync);
        NotificationsCommand = new AsyncRelayCommand(ShowNotificationsAsync);
        RefreshCommand = new AsyncRelayCommand(LoadAsync);
        GoProfileCommand = new AsyncRelayCommand(() => Shell.Current.GoToAsync("//profile"));
    }

    public ObservableCollection<Trip> Trips { get; } = new();

    public ICommand OpenTripCommand { get; }

    public ICommand CreateTripCommand { get; }

    public ICommand NotificationsCommand { get; }

    public ICommand RefreshCommand { get; }

    public ICommand GoProfileCommand { get; }

    public string Greeting => $"Привет, {_session.FirstName}! Куда в этот раз?";

    public bool HasTrips => Trips.Count > 0;

    public bool IsEmpty => Trips.Count == 0;

    public override void OnAppearing()
    {
        _ = LoadAsync();
    }

    public async Task LoadAsync()
    {
        IsBusy = true;
        try
        {
            var trips = await _store.GetTripsAsync();

            Trips.Clear();
            foreach (var trip in trips)
            {
                // пересчитываем готовность после возврата с чек-листа
                trip.NotifyChanged();
                Trips.Add(trip);
            }

            OnPropertyChanged(nameof(HasTrips));
            OnPropertyChanged(nameof(IsEmpty));
            OnPropertyChanged(nameof(Greeting));
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task OpenTripAsync(Trip? trip)
    {
        if (trip is null)
        {
            return;
        }

        await Shell.Current.GoToAsync($"{nameof(TripDetailsPage)}?tripId={trip.Id}");
    }

    private static async Task CreateTripAsync() => await Shell.Current.GoToAsync("//create");

    private static async Task ShowNotificationsAsync()
    {
        await Shell.Current.DisplayAlert(
            "Уведомления",
            "Новых уведомлений нет. Напоминание о готовности придёт за 3 дня до старта.",
            "Понятно");
    }
}
