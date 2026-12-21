namespace HikePlanner.Models;

/// <summary>Статус похода — управляет цветом и текстом «чипа» в списке походов.</summary>
public enum TripStatus
{
    /// <summary>До старта ещё больше месяца.</summary>
    Planned,

    /// <summary>Старт в ближайшие 30 дней.</summary>
    Soon,

    /// <summary>Даты уже прошли.</summary>
    Done,
}

/// <summary>Сложность маршрута.</summary>
public enum Difficulty
{
    Easy,
    Medium,
    Hard,
}

/// <summary>Статус участника команды.</summary>
public enum MemberStatus
{
    Invited,
    Confirmed,
}

/// <summary>
/// Русские склонения по числу: 1 участник / 2 участника / 5 участников.
/// </summary>
public static class Ru
{
    public static string Plural(int count, string one, string few, string many)
    {
        var mod100 = Math.Abs(count) % 100;
        var mod10 = Math.Abs(count) % 10;

        if (mod100 is >= 11 and <= 14)
        {
            return many;
        }

        return mod10 switch
        {
            1 => one,
            >= 2 and <= 4 => few,
            _ => many,
        };
    }
}
