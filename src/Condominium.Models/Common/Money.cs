namespace Condominium.Models;

// All amounts are decimal and rounded to 2 places, half away from zero (0.005 -> 0.01).
public static class Money
{
    public static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
