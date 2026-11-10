# Система за управление на етажна собственост

Дипломен проект на Кирил Димитров Ламбовски, 12В клас.

- [Обща концепция](docs/01-concept.md)
- [Проучване на сходни системи](docs/02-research.md)
- [Увод на документацията](docs/03-introduction.md)
- Скелет на решението: `Condominium.sln`, със слоеве Web, Services, Data и Models.
- База данни: MS SQL Server, EF Core Code First, начална миграция и примерни данни.

Хранилището е [публично](https://github.com/KiroKirkata/systemForManagingProprety) и достъпно за консултанта и рецензента. Основният клон е `main`.

## Стартиране

Необходими са .NET 8 и MS SQL Server. От корена на проекта изпълнете:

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

Демо профили: `resident@demo.invalid`, `manager@demo.invalid` и `admin@demo.invalid`. Паролата е зададената чрез `Seed:Password` при първото им създаване. Прегледите показват примерните данни според ролята на потребителя. Връзката към базата и паролата се пазят в User Secrets.
