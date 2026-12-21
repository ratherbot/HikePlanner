using HikePlanner.Models;

namespace HikePlanner.Services;

/// <summary>
/// «База данных» прототипа: походы хранятся в памяти и заполняются демо-данными
/// при старте приложения. Никаких сетевых запросов — только фейковые задержки.
/// </summary>
public class TripStore
{
    private readonly List<Trip> _trips = new();
    private List<Trip>? _backup;

    public TripStore()
    {
        Seed();
    }

    /// <summary>Демо-режим «пустой список» для показа пустого состояния.</summary>
    public bool IsEmptyDemoEnabled => _backup is not null;

    public async Task<IReadOnlyList<Trip>> GetTripsAsync()
    {
        await Task.Delay(160);
        return _trips.ToList();
    }

    public Trip? Find(string? tripId)
    {
        if (string.IsNullOrWhiteSpace(tripId))
        {
            return null;
        }

        return _trips.FirstOrDefault(t => t.Id == tripId);
    }

    public Trip? FirstOrNull() => _trips.FirstOrDefault();

    public async Task<Trip> CreateAsync(Trip trip)
    {
        await Task.Delay(420);
        trip.Id = Guid.NewGuid().ToString("N");
        _trips.Insert(0, trip);
        return trip;
    }

    public async Task RemoveAsync(Trip trip)
    {
        await Task.Delay(200);
        _trips.Remove(trip);
    }

    public void SetEmptyDemo(bool enabled)
    {
        if (enabled && _backup is null)
        {
            _backup = _trips.ToList();
            _trips.Clear();
            return;
        }

        if (!enabled && _backup is not null)
        {
            _trips.Clear();
            _trips.AddRange(_backup);
            _backup = null;
        }
    }

    public int TripCount => _trips.Count;

    public double TotalDistanceKm => _trips.Sum(t => t.DistanceKm);

    /// <summary>Строка статистики для профиля: «3 похода · 134 км в маршрутах».</summary>
    public string StatsLabel =>
        $"{TripCount} {Ru.Plural(TripCount, "поход", "похода", "походов")} · {TotalDistanceKm:0} км в маршрутах";

    // ===== Демо-данные =====

    private void Seed()
    {
        var today = DateTime.Today;

        _trips.Add(new Trip
        {
            Title = "Белуха — базовый лагерь",
            Place = "Алтай, Катунский хребет",
            StartDate = today.AddDays(18),
            EndDate = today.AddDays(24),
            Difficulty = Difficulty.Medium,
            DistanceKm = 68,
            NotifyOnReadiness = true,
            IsOpen = false,
            Route = Route(
                ("Тюнгур — старт", "0 км", 0),
                ("Перевал Кузуяк", "18 км · набор 700 м", 18),
                ("Перевал Каратюрек", "32 км · набор 900 м", 32),
                ("Озеро Аккемское — финиш", "68 км", 68)),
            Gear = GearTemplates.Weekend(0, 1, 3, 5, 6, 7, 8, 9, 10, 13, 14, 15, 16, 17, 18, 19, 20, 22),
            Members = Members(
                ("Пользователь Пользователь", "Организатор", MemberStatus.Confirmed, true),
                ("Алексей Морозов", "Штурман", MemberStatus.Confirmed, false),
                ("Максим Соколов", "Снаряжение", MemberStatus.Invited, false),
                ("Елена Кузнецова", "Медик", MemberStatus.Invited, false)),
        });

        _trips.Add(new Trip
        {
            Title = "Хибины за выходные",
            Place = "Кольский п-ов, Кировск",
            StartDate = today.AddDays(50),
            EndDate = today.AddDays(51),
            Difficulty = Difficulty.Easy,
            DistanceKm = 24,
            NotifyOnReadiness = true,
            IsOpen = true,
            Route = Route(
                ("Кировск — старт", "0 км", 0),
                ("Перевал Кукисвумчорр", "12 км · набор 600 м", 12),
                ("Ущелье Рамзая — финиш", "24 км", 24)),
            Gear = Packed(GearTemplates.Weekend().Take(20).ToList(), 0, 2, 4, 6, 8, 10, 12, 14, 16),
            Members = Members(
                ("Пользователь Пользователь", "Организатор", MemberStatus.Confirmed, true),
                ("Алексей Морозов", "Штурман", MemberStatus.Invited, false)),
        });

        _trips.Add(new Trip
        {
            Title = "Камчатка: Горелый",
            Place = "Вулкан Горелый",
            StartDate = today.AddDays(80),
            EndDate = today.AddDays(85),
            Difficulty = Difficulty.Hard,
            DistanceKm = 42,
            NotifyOnReadiness = false,
            IsOpen = false,
            Route = Route(
                ("Кордон «Лесная» — старт", "0 км", 0),
                ("Кратер Горелого", "21 км · набор 1100 м", 21),
                ("Тёплое озеро — финиш", "42 км", 42)),
            Gear = Packed(GearTemplates.Weekend().Take(20).ToList(), 0, 1, 10),
            Members = Members(
                ("Пользователь Пользователь", "Организатор", MemberStatus.Confirmed, true),
                ("Алексей Морозов", "Штурман", MemberStatus.Confirmed, false),
                ("Максим Соколов", "Снаряжение", MemberStatus.Invited, false),
                ("Елена Кузнецова", "Медик", MemberStatus.Invited, false),
                ("Дмитрий Волков", "Логистика", MemberStatus.Invited, false),
                ("Анна Лебедева", "Питание", MemberStatus.Invited, false)),
        });
    }

    private static List<RoutePoint> Route(params (string Name, string Detail, double Distance)[] points)
    {
        var list = points
            .Select(p => new RoutePoint { Name = p.Name, Detail = p.Detail, DistanceKm = p.Distance })
            .ToList();

        RoutePoint.Normalize(list);
        return list;
    }

    private static List<TripMember> Members(params (string Name, string Role, MemberStatus Status, bool IsYou)[] members)
    {
        return members
            .Select(m => new TripMember { Name = m.Name, Role = m.Role, Status = m.Status, IsYou = m.IsYou })
            .ToList();
    }

    private static List<GearItem> Packed(List<GearItem> items, params int[] packedIndexes)
    {
        foreach (var index in packedIndexes)
        {
            if (index >= 0 && index < items.Count)
            {
                items[index].IsPacked = true;
            }
        }

        return items;
    }
}

