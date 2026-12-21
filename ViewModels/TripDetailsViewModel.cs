using System.Windows.Input;
using HikePlanner.Mvvm;
using HikePlanner.Models;
using HikePlanner.Services;
using HikePlanner.Views;

namespace HikePlanner.ViewModels;

/// <summary>Экран похода: сводка по маршруту, снаряжению и команде.</summary>
public class TripDetailsViewModel : BaseViewModel, IQueryAttributable
{
    private readonly TripStore _store;
    private Trip? _trip;

    public TripDetailsViewModel(TripStore store)
    {
        _store = store;

        BackCommand = new AsyncRelayCommand(() => Shell.Current.GoToAsync(".."));
        OpenGearCommand = new AsyncRelayCommand(() => OpenChildAsync(nameof(GearPage)));
        OpenMembersCommand = new AsyncRelayCommand(() => OpenChildAsync(nameof(MembersPage)));
        OpenRouteCommand = new AsyncRelayCommand(ShowRouteAsync);
        MoreCommand = new AsyncRelayCommand(ShowMenuAsync);
    }

    public ICommand BackCommand { get; }

    public ICommand OpenGearCommand { get; }

    public ICommand OpenMembersCommand { get; }

    public ICommand OpenRouteCommand { get; }

    public ICommand MoreCommand { get; }

    public Trip? Trip
    {
        get => _trip;
        private set
        {
            if (SetProperty(ref _trip, value))
            {
                OnPropertyChanged(nameof(HasTrip));
            }
        }
    }

    public bool HasTrip => Trip is not null;

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        var tripId = query.TryGetValue("tripId", out var raw) ? raw?.ToString() : null;
        Trip = _store.Find(tripId);
    }

    public override void OnAppearing()
    {
        Trip?.NotifyChanged();
    }

    private async Task OpenChildAsync(string route)
    {
        if (Trip is null)
        {
            return;
        }

        await Shell.Current.GoToAsync($"{route}?tripId={Trip.Id}");
    }

    private async Task ShowRouteAsync()
    {
        if (Trip is null)
        {
            return;
        }

        var text = Trip.Route.Count == 0
            ? "Маршрут пока не задан."
            : string.Join("\n", Trip.Route.Select(p => $"• {p.Name} — {p.DetailLabel}"));

        await Shell.Current.DisplayAlert("Маршрут", text, "Понятно");
    }

    private async Task ShowMenuAsync()
    {
        var action = await Shell.Current.DisplayActionSheet(
            "Действия с походом",
            "Отмена",
            "Удалить поход",
            "Поделиться ссылкой",
            "Дублировать маршрут");

        if (action == "Удалить поход" && Trip is not null)
        {
            var confirm = await Shell.Current.DisplayAlert(
                "Удалить поход?",
                $"«{Trip.Title}» исчезнет из списка. В прототипе данные не восстановить.",
                "Удалить",
                "Отмена");

            if (confirm)
            {
                await _store.RemoveAsync(Trip);
                await Shell.Current.GoToAsync("//trips");
            }

            return;
        }

        if (action is "Поделиться ссылкой" or "Дублировать маршрут")
        {
            await Shell.Current.DisplayAlert("Прототип", $"«{action}» появится в следующей версии.", "Понятно");
        }
    }
}
