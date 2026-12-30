

using System.ComponentModel.DataAnnotations;

namespace Automobily.Contracts;

public static class CarYears
{
    public const int min = 1980;
    public static int max => DateTime.Now.Year + 1;

    public static List<string> All() =>
        Enumerable.Range(min, max - min + 1)
        .Reverse()
        .Select(y => y.ToString())
        .ToList();
}

public class CarYearAttribute : ValidationAttribute
{
    public CarYearAttribute() => ErrorMessage = "سنة الصنع غير صحيحة.";

    public override bool IsValid(object? value) =>
    value is null || (value is string s && int.TryParse(s, out var y) && y >= CarYears.min && y <= CarYears.max);
}
