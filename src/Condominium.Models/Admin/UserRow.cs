namespace Condominium.Models;

public record UserRow(string Id, string Email, string DisplayName, IReadOnlyList<string> Roles, string ManagedBuildings);
