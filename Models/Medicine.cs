using System.ComponentModel.DataAnnotations;

namespace MedicineRecords.Models;

public class Medicine
{
    public int Id { get; set; }

    [Display(Name = "Назва")]
    [Required(ErrorMessage = "Поле «{0}» є обов'язковим.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Поле «{0}» має містити від {2} до {1} символів.")]
    [RegularExpression(@"^[A-Za-zА-Яа-яІіЇїЄєҐґ0-9][A-Za-zА-Яа-яІіЇїЄєҐґ0-9 .,'’()%-]*$",
        ErrorMessage = "Поле «{0}» має починатися з літери або цифри й може містити лише літери, цифри, пробіл та символи . , ' ( ) % -")]
    public string Name { get; set; } = "";

    [Display(Name = "Діюча речовина")]
    [Required(ErrorMessage = "Поле «{0}» є обов'язковим.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Поле «{0}» має містити від {2} до {1} символів.")]
    public string ActiveSubstance { get; set; } = "";

    [Display(Name = "Виробник")]
    [Required(ErrorMessage = "Поле «{0}» є обов'язковим.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Поле «{0}» має містити від {2} до {1} символів.")]
    public string Manufacturer { get; set; } = "";

    [Display(Name = "Форма випуску")]
    [Required(ErrorMessage = "Оберіть значення поля «{0}» зі списку.")]
    [EnumDataType(typeof(MedicineForm), ErrorMessage = "Оберіть значення поля «{0}» зі списку.")]
    public MedicineForm? Form { get; set; }

    [Display(Name = "Ціна, грн")]
    [Required(ErrorMessage = "Поле «{0}» є обов'язковим.")]
    [Range(typeof(decimal), "0.01", "100000", ErrorMessage = "Поле «{0}» має бути в межах від {1} до {2}.")]
    public decimal Price { get; set; }

    [Display(Name = "Дата виготовлення")]
    [DataType(DataType.Date)]
    [Required(ErrorMessage = "Поле «{0}» є обов'язковим.")]
    [NotInFuture]
    public DateTime ProductionDate { get; set; }

    [Display(Name = "Термін придатності")]
    [DataType(DataType.Date)]
    [Required(ErrorMessage = "Поле «{0}» є обов'язковим.")]
    public DateTime ExpiryDate { get; set; }

    [Display(Name = "Кількість")]
    [Required(ErrorMessage = "Поле «{0}» є обов'язковим.")]
    [Range(0, 100000, ErrorMessage = "Поле «{0}» має бути в межах від {1} до {2}.")]
    public int Quantity { get; set; }
}
