using System.Windows.Input;
using HikePlanner.Mvvm;
using HikePlanner.Services;
using HikePlanner.Views;

namespace HikePlanner.ViewModels;

/// <summary>Экран успеха после создания похода.</summary>
public class SuccessViewModel : BaseViewModel, IQueryAttributable
{
    private readonly TripStore _store;
    private string _tripId = string.Empty;
    private string _tripTitle = "Ваш поход";

    public SuccessViewModel(TripStore store)
    {
        _store = store;

        OpenTripCommand = new AsyncRelayCommand(OpenTripAsync);
        InviteFriendsCommand = new AsyncRelayCommand(InviteFriendsAsync);
        BackToListCommand = new AsyncRelayCommand(() => Shell.Current.GoToAsync("//trips"));
    }

    public ICommand OpenTripCommand { get; }

    public ICommand InviteFriendsCommand { get; }

    public ICommand BackToListCommand { get; }

    public string TripTitle
    {
        get => _tripTitle;
        private set
        {
            if (SetProperty(ref _tripTitle, value))
            {
                OnPropertyChanged(nameof(MessageLine));
            }
        }
    }

    public string MessageLine => $"«{TripTitle}» добавлен в ваши походы.";

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        _tripId = query.TryGetValue("tripId", out var raw) ? raw?.ToString() ?? string.Empty : string.Empty;

        var trip = _store.Find(_tripId);
        if (trip is not null)
        {
            TripTitle = trip.Title;
        }
    }

    private async Task OpenTripAsync()
    {
        await Shell.Current.GoToAsync("//trips");

        if (!string.IsNullOrEmpty(_tripId))
        {
            await Shell.Current.GoToAsync($"{nameof(TripDetailsPage)}?tripId={_tripId}");
        }
    }

    private async Task InviteFriendsAsync()
    {
        await Shell.Current.GoToAsync("//trips");

        if (!string.IsNullOrEmpty(_tripId))
        {
            await Shell.Current.GoToAsync($"{nameof(MembersPage)}?tripId={_tripId}");
        }
    }
}
