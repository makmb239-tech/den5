# MedicineRecords (Практикум 2, варіант 3 — Medicines)
Запуск: `dotnet run` у папці проєкту (потрібен .NET 10 SDK) або F5 у Visual Studio 2022+.
Сторінки: /Medicines, /Medicines/Details/{id}, /Medicines/Create, /Medicines/Edit/{id}

## День 5: валідація форм
- Models/Medicine.cs — атрибути Data Annotations (Display, Required, StringLength, Range, RegularExpression, EnumDataType)
- Models/NotInFutureAttribute.cs — власний атрибут + IClientModelValidator
- Pages/Medicines/_Form.cshtml — спільні поля форми для Create і Edit
- Pages/Medicines/Create|Edit — ModelState.IsValid + перевірка унікальності «Назва + Виробник»
- wwwroot/js/notinfuture.js — клієнтська версія власного правила; wwwroot/lib — jQuery Validation (локально)
