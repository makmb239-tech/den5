using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace MedicineRecords.Models;

/// <summary>Форма випуску препарату (вибір «зі списку»).</summary>
public enum MedicineForm
{
    [Display(Name = "Таблетки")] Tablet = 1,
    [Display(Name = "Капсули")] Capsule = 2,
    [Display(Name = "Сироп")] Syrup = 3,
    [Display(Name = "Розчин для ін'єкцій")] Injection = 4,
    [Display(Name = "Мазь")] Ointment = 5,
    [Display(Name = "Краплі")] Drops = 6,
    [Display(Name = "Порошок")] Powder = 7
}

public static class MedicineFormExtensions
{
    /// <summary>Повертає український підпис з атрибута [Display].</summary>
    public static string DisplayName(this MedicineForm form) =>
        form.GetType().GetField(form.ToString())?.GetCustomAttribute<DisplayAttribute>()?.Name ?? form.ToString();
}
