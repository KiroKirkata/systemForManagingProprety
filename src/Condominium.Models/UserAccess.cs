namespace Condominium.Models;

// Constructed exclusively from authenticated server-side claims by the Web layer.
public record UserAccess(string UserId, bool IsAdministrator, bool IsManager);
