using System.ComponentModel.DataAnnotations;

namespace DormitoryRecords.Models;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public class NotInFutureAttribute : ValidationAttribute
{
    public NotInFutureAttribute()
    {
        ErrorMessage = "Поле {0} не може містити дату в майбутньому.";
    }

    public override bool IsValid(object? value)
    {
        if (value is null)
        {
            return true;
        }

        if (value is DateTime date)
        {
            return date.Date <= DateTime.Today;
        }

        if (value is DateOnly dateOnly)
        {
            return dateOnly <= DateOnly.FromDateTime(DateTime.Today);
        }

        return false;
    }

    public override string FormatErrorMessage(string name)
    {
        return string.Format(ErrorMessage ?? "Некоректна дата.", name);
    }
}