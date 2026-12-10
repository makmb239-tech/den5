using System.Globalization;
using Microsoft.AspNetCore.Localization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages(options => { })
    .AddMvcOptions(o =>
    {
        // щоб не з'являлося автоматичне "The Name field is required",
        // а показувалось наше повідомлення з AddModelError
        o.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;

        // Українські повідомлення вбудованого зв'язування моделі (число, порожнє значення, некоректний формат)
        var p = o.ModelBindingMessageProvider;
        p.SetValueMustNotBeNullAccessor(_ => "Це поле є обов'язковим.");
        p.SetValueMustBeANumberAccessor(f => $"Поле «{f}» має бути числом.");
        p.SetAttemptedValueIsInvalidAccessor((v, f) => $"Значення «{v}» некоректне для поля «{f}».");
        p.SetUnknownValueIsInvalidAccessor(f => $"Некоректне значення поля «{f}».");
        p.SetValueIsInvalidAccessor(v => $"Значення «{v}» некоректне.");
        p.SetMissingBindRequiredValueAccessor(f => $"Для поля «{f}» потрібне значення.");
    });

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

// Інваріантна культура: десятковий роздільник – крапка (щоб ціна 12.50 завжди розбиралась правильно)
var culture = CultureInfo.InvariantCulture;
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(culture),
    SupportedCultures = new List<CultureInfo> { culture },
    SupportedUICultures = new List<CultureInfo> { culture }
});

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapRazorPages();

app.Run();
