using Condominium.Models;

namespace Condominium.Services.Admin;

public interface IUserAdminService
{
    Task<List<UserRow>> ListAsync();
    Task<UserEditModel> GetAsync(string id);
    Task SaveAsync(string currentUserId, UserEditModel model);
}
