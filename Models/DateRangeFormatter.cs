using System.Globalization;

namespace HikePlanner.Models;

/// <summary>
/// Форматирование диапазона дат похода так, как в макетах:
/// «12–18 июля», «24–25 авг.», «28 июля – 2 авг.».
/// </summary>
public static class DateRangeFormatter
{
    private static readonly string[] MonthsGenitive =
    {
        "января", "февраля", "марта", "апреля", "мая", "июня",
        "июля", "августа", "сентября", "октября", "ноября", "декабря",
    };

    private static readonly string[] MonthsShort =
    {
        "янв.", "февр.", "мар.", "апр.", "мая", "июня",
        "июля", "авг.", "сент.", "окт.", "нояб.", "дек.",
    };

    public static string Format(DateTime start, DateTime end)
    {
        if (start.Date == end.Date)
        {
            return $"{start.Day} {MonthsGenitive[start.Month - 1]}";
        }

        if (start.Year != end.Year)
        {
            return $"{start.Day} {MonthsShort[start.Month - 1]} {start.Year} – {end.Day} {MonthsShort[end.Month - 1]} {end.Year}";
        }

        if (start.Month == end.Month)
        {
            return $"{start.Day}–{end.Day} {MonthsGenitive[start.Month - 1]}";
        }

        return $"{start.Day} {MonthsShort[start.Month - 1]} – {end.Day} {MonthsShort[end.Month - 1]}";
    }

    /// <summary>Длинный формат для карточки создания похода: «12 июля 2026 г.».</summary>
    public static string Long(DateTime date) =>
        date.ToString("d MMMM yyyy 'г.'", CultureInfo.GetCultureInfo("ru-RU"));
}
