using Condominium.Models;

namespace Condominium.Services.Expenses;

public interface IExpenseService
{
    Task<List<ExpenseRow>> ListAsync(UserAccess access);
    Task<List<SelectOption>> FundOptionsAsync(UserAccess access);
    Task CreateAsync(UserAccess access, ExpenseInputModel input);
}
