using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using Condominium.Data;
using Condominium.Services;
using Condominium.Web.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var connection = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Задайте ConnectionStrings:DefaultConnection чрез User Secrets или средата. Вижте README.md.");
builder.Services.AddDbContext<ApplicationDbContext>(o => o.UseSqlServer(connection));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(o =>
    {
        o.SignIn.RequireConfirmedAccount = false; // No e-mail provider yet.
        o.User.RequireUniqueEmail = true;
        o.Password.RequiredLength = 12;
        o.Lockout.MaxFailedAccessAttempts = 5;
        o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
        o.Stores.MaxLengthForKeys = 128; // Same key length as the initial migration.
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders()
    .AddErrorDescriber<BulgarianIdentityErrorDescriber>();

builder.Services.ConfigureApplicationCookie(o =>
{
    o.Cookie.Name = "Condominium.Auth";
    o.Cookie.HttpOnly = true;
    o.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    o.Cookie.SameSite = SameSiteMode.Lax;
    o.LoginPath = "/Account/Login";
    o.LogoutPath = "/Account/Logout";
    o.AccessDeniedPath = "/Account/AccessDenied";
    o.ExpireTimeSpan = TimeSpan.FromHours(8);
    o.SlidingExpiration = true;
});
builder.Services.AddAntiforgery(o =>
{
    o.Cookie.HttpOnly = true;
    o.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    o.Cookie.SameSite = SameSiteMode.Strict;
});

builder.Services.AddControllersWithViews(o =>
{
    o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
    var m = o.ModelBindingMessageProvider;
    m.SetValueMustNotBeNullAccessor(_ => "Полето е задължително.");
    m.SetMissingBindRequiredValueAccessor(_ => "Полето е задължително.");
    m.SetAttemptedValueIsInvalidAccessor((value, _) => $"Стойността „{value}“ е невалидна.");
    m.SetValueIsInvalidAccessor(value => $"Стойността „{value}“ е невалидна.");
    m.SetValueMustBeANumberAccessor(_ => "Въведете число.");
    m.SetNonPropertyAttemptedValueIsInvalidAccessor(value => $"Стойността „{value}“ е невалидна.");
    m.SetUnknownValueIsInvalidAccessor(_ => "Стойността е невалидна.");
    m.SetNonPropertyUnknownValueIsInvalidAccessor(() => "Стойността е невалидна.");
    m.SetNonPropertyValueMustBeANumberAccessor(() => "Въведете число.");
    m.SetMissingKeyOrValueAccessor(() => "Полето е задължително.");
    m.SetMissingRequestBodyRequiredValueAccessor(() => "Липсват данни в заявката.");
});
// Output Cyrillic text as-is (still HTML-encoding <, >, &, quotes) instead of &#x...; entities.
builder.Services.Configure<Microsoft.Extensions.WebEncoders.WebEncoderOptions>(o =>
    o.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));
builder.Services.AddCondominiumServices();
builder.Services.AddHostedService<VotingClosingService>();

var app = builder.Build();

if (args.Contains("--initialize-db"))
{
    if (!app.Environment.IsDevelopment())
        throw new InvalidOperationException("Началните демо данни са разрешени само в Development.");
    var password = builder.Configuration["Seed:Password"]
        ?? throw new InvalidOperationException("Задайте Seed:Password в User Secrets преди инициализацията.");
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await db.Database.MigrateAsync();
    await DemoSeeder.SeedAsync(db, scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>(),
        scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>(), password);
    Console.WriteLine("Базата данни и демонстрационните профили са инициализирани.");
    return;
}

if (app.Environment.IsDevelopment()) app.UseDeveloperExceptionPage();
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
// Custom pages for 403 / 404 (and other status codes) in every environment.
app.UseStatusCodePagesWithReExecute("/Home/Status/{0}");

// Bulgarian formatting of dates, but "." as decimal separator so that <input type=number> values bind correctly.
var culture = (CultureInfo)CultureInfo.GetCultureInfo("bg-BG").Clone();
culture.NumberFormat.NumberDecimalSeparator = ".";
culture.NumberFormat.CurrencyDecimalSeparator = ".";
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(culture),
    SupportedCultures = [culture],
    SupportedUICultures = [culture],
    RequestCultureProviders = []
});

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute("areas", "{area:exists}/{controller=Buildings}/{action=Index}/{id?}");
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
app.Run();
