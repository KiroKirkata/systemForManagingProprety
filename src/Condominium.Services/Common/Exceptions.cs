namespace Condominium.Services;

// A business rule was broken; the message is shown to the user as a validation error.
public class BusinessRuleException(string message) : Exception(message);

public class ForbiddenException() : Exception("Нямате права за това действие.");

public class NotFoundException() : Exception("Записът не е намерен.");
