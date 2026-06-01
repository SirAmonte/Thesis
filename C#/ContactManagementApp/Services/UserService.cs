using ContactManagementApp.WebUI.Models;

namespace ContactManagementApp.WebUI.Services
{

    public interface IUserService
    {
        Task<List<User>> GetAllAsync();
        Task<User?> GetByIdAsync(int id);
        Task CreateAsync(string username, string email, string password, string role);
        Task UpdateRoleAsync(int id, string role);
        Task DeleteAsync(int id);
    }

    public class UserService : IUserService
    {
        private readonly Repositories.IUserRepository _repo;
        public UserService(Repositories.IUserRepository repo) => _repo = repo;

        public Task<List<User>> GetAllAsync() => _repo.GetAllAsync();
        public Task<User?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);

        public async Task CreateAsync(string username, string email, string password, string role)
        {
            var user = new User
            {
                Username = username,
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                Role = role,
                CreatedAt = DateTime.UtcNow
            };
            await _repo.AddAsync(user);
        }

        public async Task UpdateRoleAsync(int id, string role)
        {
            var user = await _repo.GetByIdAsync(id);
            if (user == null) return;
            user.Role = role;
            await _repo.UpdateAsync(user);
        }

        public Task DeleteAsync(int id) => _repo.DeleteAsync(id);
    }
}