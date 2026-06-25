using BesprechungsraumManagementSystem.Entities;

namespace BesprechungsraumManagementSystem.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailWithRolesAsync(string email);

        Task<User?> GetByIdAsync(int id);

        Task<bool> EmailExistsAsync(string email);

        Task AddAsync(User user);

        Task SaveChangesAsync();
    }
}
