namespace Condominium.Models;

public record VotingRow(int Id, int BuildingId, string Building, string Title, DateTimeOffset OpensAt, DateTimeOffset ClosesAt,
    bool IsClosed, string State);
