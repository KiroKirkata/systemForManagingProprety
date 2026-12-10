using Condominium.Data;

namespace Condominium.Services;

// Bulgarian display texts for the enumerations, kept in one place for consistent terminology.
public static class Labels
{
    public static string Of(IssueStatus s) => s switch
    {
        IssueStatus.New => "Нов",
        IssueStatus.InProgress => "В процес",
        IssueStatus.Resolved => "Решен",
        _ => "Неизвестен"
    };

    public static string Of(OccupancyKind k) => k switch
    {
        OccupancyKind.Owner => "Собственик",
        OccupancyKind.User => "Ползвател",
        OccupancyKind.Occupant => "Обитател",
        _ => "Неизвестно"
    };

    public static string Of(TariffMethod m) => m switch
    {
        TariffMethod.PerApartment => "На апартамент",
        TariffMethod.PerResident => "На живущ",
        TariffMethod.PerIdealShare => "На 1% идеални части",
        _ => "Неизвестно"
    };

    public static string Of(VoteChoice c) => c switch
    {
        VoteChoice.For => "За",
        VoteChoice.Against => "Против",
        VoteChoice.Abstain => "Въздържал се",
        _ => "Неизвестно"
    };

    public static string Of(VoteWeightMethod m) => m switch
    {
        VoteWeightMethod.IdealShare => "По идеални части",
        VoteWeightMethod.EqualPerApartment => "Равен глас на апартамент",
        _ => "Неизвестно"
    };
}
