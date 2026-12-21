namespace HikePlanner.Models;

/// <summary>
/// Стартовые чек-листы снаряжения. В прототипе «шаблоны» — просто наборы предметов.
/// </summary>
public static class GearTemplates
{
    /// <summary>Название шаблона для шага 3 создания похода.</summary>
    public const string WeekendTitle = "поход выходного дня";

    /// <summary>Сколько предметов в шаблоне (показывается на карточке шаблона).</summary>
    public const int WeekendItemCount = 24;

    private static readonly (string Name, bool Shared, string Carrier)[] WeekendItems =
    {
        ("Палатка трёхместная", true, "Алексей"),
        ("Газовая горелка + баллоны", true, "Максим"),
        ("Аптечка первой помощи", true, "Елена"),
        ("Котлы и костровое", true, "Алексей"),
        ("Тент от дождя", true, "Максим"),
        ("Верёвка 30 м", true, "Алексей"),
        ("Фильтр для воды", true, "Максим"),
        ("Ремнабор", true, "Алексей"),
        ("Рации", true, "Елена"),
        ("Навигатор", true, "Елена"),
        ("Спальник до −5 °C", false, ""),
        ("Треккинговые палки", false, ""),
        ("Коврик (сидушка)", false, ""),
        ("Ботинки треккинговые", false, ""),
        ("Мембранная куртка", false, ""),
        ("Дождевик", false, ""),
        ("Термос", false, ""),
        ("Фонарик налобный", false, ""),
        ("Запас еды на 2 дня", false, ""),
        ("Кружка, ложка, миска", false, ""),
        ("Солнцезащитный крем", false, ""),
        ("Средства гигиены", false, ""),
        ("Паспорт и документы", false, ""),
        ("Power bank", false, ""),
    };

    /// <summary>Полный чек-лист «поход выходного дня» (все предметы не собраны).</summary>
    public static List<GearItem> Weekend()
    {
        return WeekendItems
            .Select(i => new GearItem(i.Name, i.Shared, i.Carrier))
            .ToList();
    }

    /// <summary>Чек-лист с отмеченными предметами по их индексам.</summary>
    public static List<GearItem> Weekend(params int[] packedIndexes)
    {
        var items = Weekend();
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
