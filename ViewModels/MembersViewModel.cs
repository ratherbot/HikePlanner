using System.Collections.ObjectModel;
using System.Windows.Input;
using HikePlanner.Mvvm;
using HikePlanner.Models;
using HikePlanner.Services;

namespace HikePlanner.ViewModels;

/// <summary>Команда похода: статусы участников, приглашение по ссылке.</summary>
public class MembersViewModel : BaseViewModel, IQueryAttributable
{
    private readonly TripStore _store;
    private Trip? _trip;

    public MembersViewModel(TripStore store)
    {
        _store = store;

        BackCommand = new AsyncRelayCommand(() => Shell.Current.GoToAsync(".."));
        InviteLinkCommand = new AsyncRelayCommand(ShareInviteLinkAsync);
        RevokeCommand = new AsyncRelayCommand(parameter => RevokeAsync(parameter as TripMember));
    }

    public ObservableCollection<TripMember> Members { get; } = new();

    public ICommand BackCommand { get; }

    public ICommand InviteLinkCommand { get; }

    public ICommand RevokeCommand { get; }

    public string TripTitle => _trip?.Title ?? string.Empty;

    public string CountLabel => $"{Members.Count} {Ru.Plural(Members.Count, "человек", "человека", "человек")} в команде";

    public string InviteLink => _trip is null
        ? "https://hikeplanner.app/join"
        : $"https://hikeplanner.app/join/{_trip.Id[..Math.Min(6, _trip.Id.Length)]}";

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        var tripId = query.TryGetValue("tripId", out var raw) ? raw?.ToString() : null;
        _trip = _store.Find(tripId);
        Reload();
    }

    public override void OnAppearing() => Reload();

    public void Reload()
    {
        Members.Clear();
        if (_trip is not null)
        {
            foreach (var member in _trip.Members)
            {
                Members.Add(member);
            }

            _trip.NotifyChanged();
        }

        OnPropertyChanged(nameof(TripTitle));
        OnPropertyChanged(nameof(CountLabel));
        OnPropertyChanged(nameof(InviteLink));
    }

    private async Task ShareInviteLinkAsync()
    {
        await Clipboard.SetTextAsync(InviteLink);
        await Shell.Current.DisplayAlert(
            "Ссылка скопирована",
            $"Отправьте её в мессенджер: {InviteLink}",
            "Понятно");
    }

    private async Task RevokeAsync(TripMember? member)
    {
        if (member is null || _trip is null)
        {
            return;
        }

        var confirm = await Shell.Current.DisplayAlert(
            "Отозвать приглашение?",
            $"{member.Name} больше не увидит этот поход.",
            "Отозвать",
            "Отмена");

        if (!confirm)
        {
            return;
        }

        _trip.Members.Remove(member);
        Reload();
    }
}
