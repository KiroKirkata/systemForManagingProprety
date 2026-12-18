# Система за управление на етажна собственост

Дипломен проект на Кирил Димитров Ламбовски, 12В клас.

- **GitHub:** https://github.com/KiroKirkata/systemForManagingProprety (клон `main`)
- **Документация (Google Документи):** [Текуща версия](https://docs.google.com/document/d/15V9qpe5NG8CSYaIhLA3jGqQ7JKvssXQVxrQjacnxiys/edit?usp=sharing)
- **Документация (DOCX):** [docs/Dokumentatsiya.docx](docs/Dokumentatsiya.docx) — https://github.com/KiroKirkata/systemForManagingProprety/blob/main/docs/Dokumentatsiya.docx
- **Отчет за етап 2:** [docs/Etap2.md](docs/Etap2.md) — реализирани функционалности и оставащи задачи

## Състояние — етап 2 (до 18.12.2026)

Работи основната версия: потребителската и сървърната част са свързани, операциите с базата данни работят и основният работен процес може да се покаже — начисляване на такси → частично плащане → салдо/кредит → сигнал → гласуване → отчет. Написана е Глава 2 „Проектиране и технологии“ на документацията.

## Технологии

C# / .NET 8, ASP.NET Core MVC + Razor, ASP.NET Core Identity, Entity Framework Core 8 (Code First), MS SQL Server, HTML5/CSS3/JavaScript.

Решението `Condominium.sln` има четири проекта: `Condominium.Web` (контролери, изгледи, Admin area), `Condominium.Services` (бизнес логика, шаблони Strategy и Observer), `Condominium.Data` (същности, DbContext, миграции, примерни данни) и `Condominium.Models` (модели за изгледите с валидации на български).

## Стартиране

Необходими са .NET 8 SDK и MS SQL Server (или LocalDB). От корена на проекта изпълнете:

```powershell
dotnet tool restore
dotnet build Condominium.sln
dotnet user-secrets set 'ConnectionStrings:DefaultConnection' '<SQL Server връзка>' --project src/Condominium.Web
$demoPassword = Read-Host 'Демо парола — поне 12 знака, главна и малка буква, цифра и специален знак' -MaskInput
dotnet user-secrets set 'Seed:Password' $demoPassword --project src/Condominium.Web
$demoPassword = $null
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet run --project src/Condominium.Web -- --initialize-db
dotnet run --project src/Condominium.Web
```

Адрес: **https://localhost:7186**. При нужда доверете локалния сертификат с `dotnet dev-certs https --trust`.

`--initialize-db` прилага миграциите (включително новата `Stage2Workflows`, ако базата е от етап 1) и създава примерните данни само в среда Development.

| Демо профил | Роля |
|---|---|
| `resident@demo.invalid` | Живущ — собственик на ап. 1 |
| `resident2@demo.invalid` | Живущ — собственик на ап. 2 |
| `manager@demo.invalid` | Домоуправител |
| `admin@demo.invalid` | Администратор |

Паролата е зададената чрез `Seed:Password`. Връзката към базата и паролата се пазят в User Secrets, а не в хранилището.

## Демонстрация на основния процес

1. Вход като `manager@demo.invalid` → **Задължения → Начисляване** за следващия месец (повторното начисляване за същия месец се отказва).
2. **Плащания → Отчитане** на частична сума за ап. 1 — вижте разпределението по най-старите задължения и новото салдо; при надплащане остава кредит.
3. Вход като `resident@demo.invalid` → табло, задължения, **Сигнали → Нов сигнал**; домоуправителят сменя статуса, живущият получава известие.
4. **Гласувания** — живущите собственици гласуват по веднъж за апартамент; резултатът се изчислява по идеални части, кворум и мнозинство и се записва след срока.
5. **Отчети** — наличност по фондове и месечен отчет; `admin@demo.invalid` управлява сгради, апартаменти, фондове, тарифи и потребители.
