using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MedicineRecords.Models;

namespace MedicineRecords.Pages.Medicines;

public class EditModel : PageModel
{
    [BindProperty]
    public Medicine Medicine { get; set; } = new();

    public IActionResult OnGet(int id)
    {
        var m = MedicineStore.Find(id);
        if (m == null) return NotFound();

        // копія, щоб не змінювати об'єкт у сховищі до натискання «Зберегти»
        Medicine = new Medicine
        {
            Id = m.Id, Name = m.Name, ActiveSubstance = m.ActiveSubstance, Manufacturer = m.Manufacturer,
            Form = m.Form, Price = m.Price, ProductionDate = m.ProductionDate,
            ExpiryDate = m.ExpiryDate, Quantity = m.Quantity
        };
        return Page();
    }

    public IActionResult OnPost(int id)
    {
        if (MedicineStore.Find(id) == null) return NotFound();
        Medicine.Id = id;

        if (!ModelState.IsValid) return Page();

        // унікальність пари «назва + виробник» – з виключенням поточного запису
        if (MedicineStore.IsDuplicate(Medicine.Name, Medicine.Manufacturer, excludeId: id))
            ModelState.AddModelError(string.Empty,
                $"Препарат «{Medicine.Name.Trim()}» від виробника «{Medicine.Manufacturer.Trim()}» уже зареєстрований.");

        if (!ModelState.IsValid) return Page();

        MedicineStore.Update(Medicine);
        TempData["Message"] = $"Препарат «{Medicine.Name}» оновлено.";
        return RedirectToPage("Index");
    }
}
