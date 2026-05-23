namespace MediLink.Helpers;

public static class ValidationHelper
{
    public static bool HasValue(string? value)
    {
        return !string.IsNullOrWhiteSpace(value);
    }

    public static bool IsPositive(decimal value)
    {
        return value > 0;
    }

    public static bool IsPositive(int value)
    {
        return value > 0;
    }
}
