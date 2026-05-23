namespace MediLink.Helpers;

public static class DateHelper
{
    public static int CalculateAge(DateOnly dateOfBirth)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var age = today.Year - dateOfBirth.Year;

        if (dateOfBirth > today.AddYears(-age))
        {
            age--;
        }

        return age;
    }

    public static bool IsToday(DateTime dateTime)
    {
        return dateTime.Date == DateTime.Today;
    }
}
