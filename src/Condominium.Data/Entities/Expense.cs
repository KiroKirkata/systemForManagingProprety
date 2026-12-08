using System.ComponentModel.DataAnnotations;

namespace Condominium.Data;

public class Expense
{
    public int Id { get; set; }
    public int FundId { get; set; }
    public Fund Fund { get; set; } = null!;
    public decimal Amount { get; set; }
    public DateOnly Date { get; set; }
    [MaxLength(100)] public string Category { get; set; } = "Други";
    [MaxLength(500)] public string Description { get; set; } = "";
}
