using System.Collections.ObjectModel;
using System.Windows.Input;
using HikePlanner.Mvvm;
using HikePlanner.Models;
using HikePlanner.Services;

namespace HikePlanner.ViewModels;

/// <summary>Чек-лист снаряжения похода: общее и личное.</summary>
public class GearViewModel : BaseViewModel, IQueryAttributable
{
    private readonly TripStore _store;
    private Trip? _trip;

    public GearViewModel(TripStore store)
    {
        _store = store;

        BackCommand = new AsyncRelayCommand(() => Shell.Current.GoToAsync(".."));
        ToggleCommand = new AsyncRelayCommand(parameter => ToggleAsync(parameter as GearItem));
        AddItemCommand = new AsyncRelayCommand(AddItemAsync);
    }

    public ObservableCollection<GearItem> SharedItems { get; } = new();

    public ObservableCollection<GearItem> PersonalItems { get; } = new();

    public ICommand BackCommand { get; }

    public ICommand ToggleCommand { get; }

    public ICommand AddItemCommand { get; }

    public string TripTitle => _trip?.Title ?? string.Empty;

    public string GearSummary => _trip?.GearSummary ?? "Собрано 0 из 0";

    public string GearPercentLabel => _trip?.GearPercentLabel ?? "0%";

    public double Progress => _trip?.Readiness ?? 0;

    public bool HasShared => SharedItems.Count > 0;

    public bool HasPersonal => PersonalItems.Count > 0;

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        var tripId = query.TryGetValue("tripId", out var raw) ? raw?.ToString() : null;
        _trip = _store.Find(tripId);
        Reload();
    }

    public override void OnAppearing() => Reload();

    public async Task ToggleAsync(GearItem? item)
    {
        if (item is null || _trip is null)
        {
            return;
        }

        item.IsPacked = !item.IsPacked;
        _trip.NotifyChanged();
        RaiseProgress();

        // «Сохранение» в фейковом сервисе — просто задержка, чтобы UI успел отрисоваться.
        await Task.Delay(60);
    }

    public void Reload()
    {
        SharedItems.Clear();
        PersonalItems.Clear();

        if (_trip is not null)
        {
            foreach (var item in _trip.Gear.Where(g => g.IsShared))
            {
                SharedItems.Add(item);
            }

            foreach (var item in _trip.Gear.Where(g => !g.IsShared))
            {
                PersonalItems.Add(item);
            }
        }

        OnPropertyChanged(nameof(TripTitle));
        OnPropertyChanged(nameof(HasShared));
        OnPropertyChanged(nameof(HasPersonal));
        RaiseProgress();
    }

    private void RaiseProgress()
    {
        OnPropertyChanged(nameof(GearSummary));
        OnPropertyChanged(nameof(GearPercentLabel));
        OnPropertyChanged(nameof(Progress));
    }

    private async Task AddItemAsync()
    {
        if (_trip is null)
        {
            return;
        }

        var name = await Shell.Current.DisplayPromptAsync(
            "Новый предмет",
            "Что берём в этот поход?",
            accept: "Добавить",
            cancel: "Отмена",
            placeholder: "Например, треккинговая куртка");

        if (string.IsNullOrWhiteSpace(name))
        {
            return;
        }

        var kind = await Shell.Current.DisplayActionSheet(
            "Тип снаряжения",
            "Отмена",
            null,
            "Общее (несёт кто-то один)",
            "Личное (у каждого своё)");

        if (kind is null or "Отмена")
        {
            return;
        }

        var isShared = kind.StartsWith("Общее", StringComparison.Ordinal);
        _trip.Gear.Add(new GearItem(name.Trim(), isShared, isShared ? "не назначен" : string.Empty));
        _trip.NotifyChanged();
        Reload();
    }
}
