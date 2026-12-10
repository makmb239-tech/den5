namespace MedicineRecords.Models;

/// <summary>Статичне сховище в пам'яті (замість БД).</summary>
public static class MedicineStore
{
    private static readonly object _lock = new();
    private static readonly List<Medicine> _items = new()
    {
        new() { Id = 1, Name = "Парацетамол",  ActiveSubstance = "Парацетамол",  Manufacturer = "Дарниця",         Form = MedicineForm.Tablet,    Price = 45.50m,  ProductionDate = new DateTime(2025, 5, 1),  ExpiryDate = new DateTime(2027, 5, 1),   Quantity = 120 },
        new() { Id = 2, Name = "Ібупрофен",    ActiveSubstance = "Ібупрофен",    Manufacturer = "Фармак",          Form = MedicineForm.Capsule,   Price = 78.00m,  ProductionDate = new DateTime(2025, 9, 15), ExpiryDate = new DateTime(2027, 9, 15),  Quantity = 80 },
        new() { Id = 3, Name = "Амоксицилін",  ActiveSubstance = "Амоксицилін",  Manufacturer = "Київмедпрепарат", Form = MedicineForm.Capsule,   Price = 132.40m, ProductionDate = new DateTime(2024, 12, 20), ExpiryDate = new DateTime(2026, 12, 20), Quantity = 35 },
        new() { Id = 4, Name = "Цетиризин",    ActiveSubstance = "Цетиризин",    Manufacturer = "Здоров'я",        Form = MedicineForm.Drops,     Price = 96.90m,  ProductionDate = new DateTime(2025, 2, 10), ExpiryDate = new DateTime(2028, 2, 10),  Quantity = 60 },
        new() { Id = 5, Name = "Омепразол",    ActiveSubstance = "Омепразол",    Manufacturer = "Артеріум",        Form = MedicineForm.Capsule,   Price = 110.00m, ProductionDate = new DateTime(2025, 11, 30), ExpiryDate = new DateTime(2027, 11, 30), Quantity = 50 },
    };
    private static int _nextId = 6;

    public static List<Medicine> GetAll()
    {
        lock (_lock) return _items.ToList();
    }

    public static Medicine? Find(int id)
    {
        lock (_lock) return _items.FirstOrDefault(m => m.Id == id);
    }

    public static void Add(Medicine m)
    {
        lock (_lock)
        {
            m.Id = _nextId++;
            _items.Add(m);
        }
    }

    /// <summary>Чи існує препарат з такою самою парою «назва + виробник» (excludeId – запис, який редагується).</summary>
    public static bool IsDuplicate(string name, string manufacturer, int excludeId = 0)
    {
        lock (_lock)
            return _items.Any(m => m.Id != excludeId
                && m.Name.Trim().Equals(name.Trim(), StringComparison.OrdinalIgnoreCase)
                && m.Manufacturer.Trim().Equals(manufacturer.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    public static bool Update(Medicine updated)
    {
        lock (_lock)
        {
            var m = _items.FirstOrDefault(x => x.Id == updated.Id);
            if (m == null) return false;
            m.Name = updated.Name;
            m.ActiveSubstance = updated.ActiveSubstance;
            m.Manufacturer = updated.Manufacturer;
            m.Form = updated.Form;
            m.Price = updated.Price;
            m.ProductionDate = updated.ProductionDate;
            m.ExpiryDate = updated.ExpiryDate;
            m.Quantity = updated.Quantity;
            return true;
        }
    }

    public static bool Remove(int id)
    {
        lock (_lock)
        {
            var m = _items.FirstOrDefault(x => x.Id == id);
            return m != null && _items.Remove(m);
        }
    }
}
