namespace Condominium.Models;

public record IssueRow(int Id, int ApartmentId, string Building, string Apartment, string Title, int Status,
    string StatusText, DateTimeOffset CreatedAt, string SubmittedBy);
