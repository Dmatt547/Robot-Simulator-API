using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserDataAccess
{
    Task<IEnumerable<UserModel>> GetAllUsersAsync();
    Task<IEnumerable<UserModel>> GetAdminUsersAsync();
    Task<UserModel?> GetUserByIdAsync(int id);
    Task<UserModel?> GetUserByEmailAsync(string email);
    Task<UserModel> AddUserAsync(UserModel user);
    Task UpdateUserAsync(UserModel user);
    Task DeleteUserAsync(int id);
} 