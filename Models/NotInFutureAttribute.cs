using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace MedicineRecords.Models;

/// <summary>
/// Власне правило: дата не може бути пізнішою за сьогодні.
/// ValidationAttribute – серверна перевірка; IClientModelValidator – додає data-val-* атрибути в HTML,
/// щоб таку ж перевірку виконував браузер (див. wwwroot/js/notinfuture.js).
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public class NotInFutureAttribute : ValidationAttribute, IClientModelValidator
{
    public NotInFutureAttribute() : base("Поле «{0}» не може бути пізнішим за сьогоднішню дату.") { }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null) return ValidationResult.Success;   // порожнє значення перевіряє [Required]

        if (value is DateTime date && date.Date > DateTime.Today)
        {
            return new ValidationResult(
                FormatErrorMessage(validationContext.DisplayName),
                new[] { validationContext.MemberName! });
        }
        return ValidationResult.Success;
    }

    // Клієнтська частина: у розмітку потрапляють data-val="true" і data-val-notinfuture="повідомлення"
    public void AddValidation(ClientModelValidationContext context)
    {
        Merge(context.Attributes, "data-val", "true");
        Merge(context.Attributes, "data-val-notinfuture",
            FormatErrorMessage(context.ModelMetadata.GetDisplayName()));
    }

    private static void Merge(IDictionary<string, string> attrs, string key, string value)
    {
        if (!attrs.ContainsKey(key)) attrs.Add(key, value);
    }
}
