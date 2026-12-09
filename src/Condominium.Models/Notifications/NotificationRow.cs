namespace Condominium.Models;

public record NotificationRow(int Id, string Message, string? Link, DateTimeOffset CreatedAt, bool IsRead);
