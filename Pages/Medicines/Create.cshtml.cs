using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MedicineRecords.Models;

namespace MedicineRecords.Pages.Medicines;

public class CreateModel : PageModel
{
    [BindProperty]
    public Medicine Medicine { get; set; } = new()
    {
        ProductionDate = DateTime.Today,
        ExpiryDate = DateTime.Today.AddYears(2),
        Quantity = 1
    };

    public void OnGet() { }

    public IActionResult OnPost()
    {
        // 1. Правила з Data Annotations (Required, StringLength, Range, RegularExpression, NotInFuture ...)
        if (!ModelState.IsValid) return Page();

        // 2. Додаткова перевірка: пара «назва + виробник» має бути унікальною
        if (MedicineStore.IsDuplicate(Medicine.Name, Medicine.Manufacturer))
            ModelState.AddModelError(string.Empty,
                $"Препарат «{Medicine.Name.Trim()}» від виробника «{Medicine.Manufacturer.Trim()}» уже зареєстрований.");

        if (!ModelState.IsValid) return Page();

        MedicineStore.Add(Medicine);
        TempData["Message"] = $"Препарат «{Medicine.Name}» додано.";
        return RedirectToPage("Index");          // Post-Redirect-Get
    }
}
