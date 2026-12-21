using System.Collections.ObjectModel;
using System.Windows.Input;
using HikePlanner.Mvvm;
using HikePlanner.Models;
using HikePlanner.Services;
using HikePlanner.Views;

namespace HikePlanner.ViewModels;

/// <summary>
/// Мастер создания похода из трёх шагов: основное → маршрут → команда и снаряжение.
/// </summary>
public class CreateTripViewModel : BaseViewModel
{
    private readonly TripStore _store;
    private readonly AppSession _session;

    private int _currentStep = 1;
    private string _title = string.Empty;
    private string _place = string.Empty;
    private DateTime _startDate = DateTime.Today.AddDays(14);
    private DateTime _endDate = DateTime.Today.AddDays(16);
    private string _inviteEmail = string.Empty;
    private string _inviteError = string.Empty;
    private bool _notifyOnReadiness = true;
    private bool _isOpen;

    public CreateTripViewModel(TripStore store, AppSession session)
    {
        _store = store;
        _session = session;

        NextCommand = new AsyncRelayCommand(NextAsync);
        BackCommand = new AsyncRelayCommand(BackAsync);
        CancelCommand = new AsyncRelayCommand(() => Shell.Current.GoToAsync("//trips"));
        AddPointCommand = new AsyncRelayCommand(AddPointAsync);
        InviteCommand = new AsyncRelayCommand(InviteAsync);
        SelectDifficultyCommand = new RelayCommand(SelectDifficulty);
        RemoveInviteCommand = new RelayCommand(RemoveInvite);

        Reset();
    }

    public ObservableCollection<DifficultyOption> DifficultyOptions { get; } = new();

    public ObservableCollection<RoutePoint> RoutePoints { get; } = new();

    public ObservableCollection<string> Invites { get; } = new();

    public ICommand NextCommand { get; }

    public ICommand BackCommand { get; }

    public ICommand CancelCommand { get; }

    public ICommand AddPointCommand { get; }

    public ICommand InviteCommand { get; }

    public ICommand SelectDifficultyCommand { get; }

    public ICommand RemoveInviteCommand { get; }

    /// <summary>Поход создан — при следующем открытии мастера показываем чистую форму.</summary>
    public bool IsCompleted { get; private set; }

    // ===== Шаги =====

    public int CurrentStep
    {
        get => _currentStep;
        private set
        {
            if (SetProperty(ref _currentStep, value))
            {
                OnPropertyChanged(nameof(StepCaption));
                OnPropertyChanged(nameof(Progress));
                OnPropertyChanged(nameof(IsStep1));
                OnPropertyChanged(nameof(IsStep2));
                OnPropertyChanged(nameof(IsStep3));
                OnPropertyChanged(nameof(IsFirstStep));
                OnPropertyChanged(nameof(CanGoBack));
                OnPropertyChanged(nameof(NextButtonText));
            }
        }
    }

    public string StepCaption => CurrentStep switch
    {
        1 => "Шаг 1 из 3 — основное",
        2 => "Шаг 2 из 3 — маршрут",
        _ => "Шаг 3 из 3 — команда и снаряжение",
    };

    public double Progress => CurrentStep / 3d;

    public bool IsStep1 => CurrentStep == 1;

    public bool IsStep2 => CurrentStep == 2;

    public bool IsStep3 => CurrentStep == 3;

    public bool IsFirstStep => CurrentStep == 1;

    public bool CanGoBack => CurrentStep > 1;

    public string NextButtonText => CurrentStep == 3 ? "Создать поход" : "Далее";

    // ===== Шаг 1 =====

    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    public string Place
    {
        get => _place;
        set => SetProperty(ref _place, value);
    }

    public DateTime StartDate
    {
        get => _startDate;
        set
        {
            if (SetProperty(ref _startDate, value) && _endDate < value)
            {
                EndDate = value;
            }
        }
    }

    public DateTime EndDate
    {
        get => _endDate;
        set => SetProperty(ref _endDate, value);
    }

    public Difficulty SelectedDifficulty { get; private set; } = Difficulty.Medium;

    // ===== Шаг 2 =====

    public bool HasRoute => RoutePoints.Count > 0;

    public string RouteSummary => RoutePoints.Count == 0
        ? "Добавьте хотя бы одну точку"
        : $"{RoutePoints[0].Name} — {RoutePoints[^1].Name}";

    // ===== Шаг 3 =====

    public string InviteEmail
    {
        get => _inviteEmail;
        set
        {
            if (SetProperty(ref _inviteEmail, value))
            {
                InviteError = string.Empty;
            }
        }
    }

    public string InviteError
    {
        get => _inviteError;
        set => SetProperty(ref _inviteError, value);
    }

    public bool HasInvites => Invites.Count > 0;

    public bool NotifyOnReadiness
    {
        get => _notifyOnReadiness;
        set => SetProperty(ref _notifyOnReadiness, value);
    }

    public bool IsOpen
    {
        get => _isOpen;
        set => SetProperty(ref _isOpen, value);
    }

    public string TemplateTitle => $"Шаблон: {GearTemplates.WeekendTitle}";

    public string TemplateItemsLabel => $"{GearTemplates.WeekendItemCount} предмета";

    public string TemplateHint => "Палатка, горелка, аптечка, спальник…";

    public bool IsBusyCreating => IsBusy;

    // ===== Действия =====

    /// <summary>Сбрасывает мастер после успешного создания похода.</summary>
    public void ResetIfCompleted()
    {
        if (!IsCompleted)
        {
            return;
        }

        IsCompleted = false;
        Reset();
    }

    public void Reset()
    {
        CurrentStep = 1;
        Title = string.Empty;
        Place = string.Empty;
        StartDate = DateTime.Today.AddDays(14);
        EndDate = DateTime.Today.AddDays(16);
        InviteEmail = string.Empty;
        InviteError = string.Empty;
        NotifyOnReadiness = true;
        IsOpen = false;

        RoutePoints.Clear();
        Invites.Clear();

        DifficultyOptions.Clear();
        DifficultyOptions.Add(new DifficultyOption(Difficulty.Easy, "Лёгкий"));
        DifficultyOptions.Add(new DifficultyOption(Difficulty.Medium, "Средний"));
        DifficultyOptions.Add(new DifficultyOption(Difficulty.Hard, "Сложный"));
        SelectDifficulty(DifficultyOptions[1]);

        RoutePoints.Add(new RoutePoint { Name = "Старт", Detail = "0 км", DistanceKm = 0 });
        RoutePoint.Normalize(RoutePoints);

        RaiseRoute();
    }

    private async Task NextAsync()
    {
        if (CurrentStep == 1)
        {
            if (string.IsNullOrWhiteSpace(Title))
            {
                await Shell.Current.DisplayAlert("Шаг 1", "Укажите название похода — например, «Белуха — базовый лагерь».", "Хорошо");
                return;
            }

            if (string.IsNullOrWhiteSpace(Place))
            {
                await Shell.Current.DisplayAlert("Шаг 1", "Добавьте место: район, хребет или точку старта.", "Хорошо");
                return;
            }

            if (EndDate < StartDate)
            {
                await Shell.Current.DisplayAlert("Шаг 1", "Дата окончания раньше даты старта.", "Исправить");
                return;
            }

            CurrentStep = 2;
            return;
        }

        if (CurrentStep == 2)
        {
            CurrentStep = 3;
            return;
        }

        await CreateAsync();
    }

    private async Task BackAsync()
    {
        if (CurrentStep > 1)
        {
            CurrentStep--;
            return;
        }

        await Shell.Current.GoToAsync("//trips");
    }

    private async Task AddPointAsync()
    {
        var name = await Shell.Current.DisplayPromptAsync(
            "Новая точка маршрута",
            "Название точки: перевал, озеро, привал…",
            accept: "Добавить",
            cancel: "Отмена",
            placeholder: "Например, Перевал Кузуяк");

        if (string.IsNullOrWhiteSpace(name))
        {
            return;
        }

        var lastDistance = RoutePoints.Count > 0 ? RoutePoints[^1].DistanceKm : 0;
        var distance = lastDistance + 8;
        RoutePoints.Add(new RoutePoint { Name = name.Trim(), Detail = $"{distance:0} км", DistanceKm = distance });
        RoutePoint.Normalize(RoutePoints);
        RaiseRoute();
    }
    private async Task InviteAsync()
    {
        if (!ValidationRules.IsValidEmail(InviteEmail))
        {
            InviteError = "Введите корректный email";
            return;
        }

        var email = InviteEmail.Trim().ToLowerInvariant();
        if (Invites.Contains(email))
        {
            InviteError = "Этот участник уже приглашён";
            return;
        }

        Invites.Add(email);
        InviteEmail = string.Empty;
        InviteError = string.Empty;
        OnPropertyChanged(nameof(HasInvites));
        await Task.Delay(120);
    }

    private void RemoveInvite(object? parameter)
    {
        if (parameter is string email && Invites.Remove(email))
        {
            OnPropertyChanged(nameof(HasInvites));
        }
    }

    private void SelectDifficulty(object? parameter)
    {
        if (parameter is not DifficultyOption option)
        {
            return;
        }

        foreach (var item in DifficultyOptions)
        {
            item.IsSelected = item.Value == option.Value;
        }

        SelectedDifficulty = option.Value;
    }

    private void RaiseRoute()
    {
        OnPropertyChanged(nameof(HasRoute));
        OnPropertyChanged(nameof(RouteSummary));
    }

    private async Task CreateAsync()
    {
        IsBusy = true;
        try
        {
            var trip = new Trip
            {
                Title = Title.Trim(),
                Place = Place.Trim(),
                StartDate = StartDate,
                EndDate = EndDate,
                Difficulty = SelectedDifficulty,
                DistanceKm = RoutePoints.Count > 1 ? RoutePoints[^1].DistanceKm : 0,
                NotifyOnReadiness = NotifyOnReadiness,
                IsOpen = IsOpen,
                Route = RoutePoints.ToList(),
                Gear = GearTemplates.Weekend(),
                Members = BuildMembers(),
            };

            RoutePoint.Normalize(trip.Route);
            if (trip.Route.Count == 0)
            {
                trip.Route.Add(new RoutePoint { Name = $"{trip.Place} — старт", Detail = "0 км" });
                RoutePoint.Normalize(trip.Route);
            }

            var created = await _store.CreateAsync(trip);
            IsCompleted = true;

            await Shell.Current.GoToAsync($"{nameof(SuccessPage)}?tripId={created.Id}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private List<TripMember> BuildMembers()
    {
        var members = new List<TripMember>
        {
            new()
            {
                Name = string.IsNullOrWhiteSpace(_session.Name) ? "Вы" : _session.Name,
                Email = _session.Email,
                Role = "Организатор",
                Status = MemberStatus.Confirmed,
                IsYou = true,
            },
        };

        foreach (var email in Invites)
        {
            members.Add(new TripMember
            {
                Name = email.Split('@')[0],
                Email = email,
                Role = "Участник",
                Status = MemberStatus.Invited,
            });
        }

        return members;
    }

}
