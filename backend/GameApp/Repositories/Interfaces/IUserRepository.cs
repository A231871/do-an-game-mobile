using GameApp.Core.Models;

namespace GameApp.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetUserById(Guid id);
        Task<User?> GetUserByUsername(string username);
        Task<List<User>> GetUsers();
        Task AddUser(User user);
        Task UpdateUser(User user);
        Task<bool> UserExists(string username, string email);
    }
}