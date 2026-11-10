# Система за управление на етажна собственост

Дипломен проект на **Кирил Димитров Ламбовски, 12В клас**. Ръководител консултант: **Лечо Лечев**.

Този пакет обхваща само **първия етап със срок 16.11.2026 г.**: обща концепция, проучване, увод на документацията, скелет на решението и база данни. Работното решение е **Condominium.sln**.

## Съдържание на първия етап

| Изискване | Материал |
|---|---|
| Обща концепция | [Концепция](docs/01-concept.md) |
| Приключено проучване | [Анализ на три системи, сравнение, изводи и източници](docs/02-research.md) |
| Написан увод | [Актуалност, обект, предмет, цел и задачи](docs/03-introduction.md) |
| Скелет на решението | `Condominium.sln` и четири проекта в `src/` |
| База данни | Entities, DbContext, `InitialCreate` миграция и `DemoSeeder` в `Condominium.Data` |
| Достъп за консултанта и рецензента | [Публично хранилище](https://github.com/KiroKirkata/systemForManagingProprety); засега без покани за сътрудници по указание на възложителя |

## Структура

```text
Condominium.sln
src/
  Condominium.Web/       MVC контролери и начални изгледи, Identity, конфигурация
  Condominium.Services/  Ограничени по потребител заявки за преглед
  Condominium.Data/      Същности, DbContext, миграция и начални данни
  Condominium.Models/    Пет модела за изгледите
docs/                   Концепция, проучване и увод
```

Петте предметни страници — апартаменти, начисления, плащания, сигнали и гласувания — са начални прегледи на данните. Не са реализирани генериране на такси, въвеждане и разпределяне на плащания, обработка на сигнали, подаване на вот или административен CRUD. Те принадлежат на следващите етапи.

## Локално стартиране

Необходими са .NET SDK с поддръжка на `net8.0`, ASP.NET Core 8 runtime и MS SQL Server. На Windows може да се използва SQL Server Express LocalDB. Командите по-долу са за PowerShell от корена на хранилището.

```powershell
dotnet tool restore
dotnet restore Condominium.sln
dotnet build Condominium.sln
```

Настройките се съхраняват чрез User Secrets на Web проекта. Не записвайте действителната връзка или паролата в `appsettings.json` и Git. Идентификаторът на хранилището за тайни е `FinalProject-Condominium-Stage1`.

```powershell
# Заменете стойността със своя SQL Server връзка към отделна демо база.
dotnet user-secrets set 'ConnectionStrings:DefaultConnection' '<вашата SQL Server връзка>' --project src/Condominium.Web

# Паролата трябва да е поне 12 знака, с главни и малки букви, цифра и специален знак.
$demoPassword = Read-Host 'Парола за трите демо профила' -MaskInput
dotnet user-secrets set 'Seed:Password' $demoPassword --project src/Condominium.Web
$demoPassword = $null

$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet run --project src/Condominium.Web -- --initialize-db
dotnet run --project src/Condominium.Web
```

`--initialize-db` прилага съществуващата миграция и зарежда началните данни, след което приключва. Повторното последователно изпълнение не дублира демо записите. Командата е разрешена само в Development и е предназначена за отделна учебна база; не я стартирайте едновременно в няколко процеса. Обикновеното стартиране не променя автоматично схемата и не зарежда данни.

Отворете **https://localhost:7186**. При нужда доверете локалния сертификат с `dotnet dev-certs https --trust`. Входът използва защитена HTTPS бисквитка. Identity е началната стандартна реализация; пълният български интерфейс и клиентските валидации предстоят.

| Профил | Роля | Начален достъп |
|---|---|---|
| `resident@demo.invalid` | Resident | Апартамент 1 и неговите данни |
| `manager@demo.invalid` | Manager | Възложената демо сграда |
| `admin@demo.invalid` | Administrator | Общ преглед |

Паролата е стойността на `Seed:Password` при първото създаване на профилите. Промяна на настройката след това не променя съществуващите Identity пароли. В подготвената локална среда настройките вече са записани в User Secrets; те не се пренасят с кода. Могат да се прегледат чрез Visual Studio → Manage User Secrets за Web проекта. Регистрация на нов Identity профил не предоставя автоматично предметна роля или апартамент.

## База данни

Началният модел съдържа `Building`, `Apartment`, `Resident`, `BuildingManager`, `Fund`, `Tariff`, `MonthlyFee`, `Payment`, `PaymentAllocation`, `Expense`, `Issue`, `Voting`, `Vote` и `Notification`, както и стандартните Identity таблици с `ApplicationUser`.

Връзката живущ–апартамент е много към много с вид на обитаване и одобрение. Домоуправителят има отделно възлагане към сграда. Финансовите стойности са `decimal(18,2)`, а процентите — `decimal(9,6)`. Начислението е уникално за апартамент и месец; началният модел допуска едно начисление с избрана тарифа за този период. Вотът е уникален за апартамент и гласуване. Съставните външни ключове ограничават смесване на сгради и разпределяне на плащане към чужд апартамент. Изтриването на свързани записи е ограничено за запазване на историята.

Началните данни включват една сграда, три апартамента с общо 100% идеални части, два фонда, три примерни тарифи, три роли и три демо потребителя. Заредени са девет фиксирани начисления за септември–ноември 2026 г., едно частично плащане и неговото разпределение, един сигнал, една учебна анкета и известие. Това са примерни записи, а не изпълнение на бъдещите бизнес алгоритми. Проверки за срок, представителна власт, общ размер на разпределенията и допустимост на тарифата ще бъдат добавени с бизнес услугите.

```powershell
# Прилагане само на схемата, без начални профили и записи:
dotnet ef database update --project src/Condominium.Data --startup-project src/Condominium.Web

# Проверка дали моделът и миграцията съвпадат:
dotnet ef migrations has-pending-model-changes --project src/Condominium.Data --startup-project src/Condominium.Web
```

## Проверка на първия етап

На 10.11.2026 г. новото решение е компилирано успешно без предупреждения. Миграцията е приложена върху реален SQL Server LocalDB и началните данни са заредени повторно без дублиране. Проверени са ограниченията за повторно начисление, повторен вот, невалидни идеални части, разпределение между различни апартаменти и вот от друга сграда. Проверени са входът за трите роли, петте начални прегледа, пренасочването на анонимен потребител и ограниченият достъп на демо живущия. Това са проверки на скелета; не се заявява завършено тестване или покритие на бъдещата бизнес логика.

## Клон на първия етап

Промените за първия етап са в основния клон [`main`](https://github.com/KiroKirkata/systemForManagingProprety/tree/main). Хранилището е публично и достъпно за четене без покана. За изтегляне:

```powershell
git clone --branch main https://github.com/KiroKirkata/systemForManagingProprety.git
```

## Технически източници

- [Microsoft Learn — SQL Server provider за EF Core](https://learn.microsoft.com/en-us/ef/core/providers/sql-server/)
- [Microsoft Learn — ASP.NET Core Identity](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity?view=aspnetcore-8.0)
- [Microsoft Learn — EF Core migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/)

Източниците за сравнителното проучване са посочени в [Глава 1](docs/02-research.md).
