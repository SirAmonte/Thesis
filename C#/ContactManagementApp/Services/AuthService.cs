using ContactManagementApp.WebUI.Models;

namespace ContactManagementApp.WebUI.Services
{

    public interface IAuthService
    {
        Task<User?> ValidateAsync(string email, string password);
    }

    public class AuthService : IAuthService
    {
        private readonly Repositories.IUserRepository _users;
        public AuthService(Repositories.IUserRepository users) => _users = users;

        public async Task<User?> ValidateAsync(string email, string password)
        {
            var user = await _users.GetByEmailAsync(email);
            if (user == null) return null;
            return BCrypt.Net.BCrypt.Verify(password, user.PasswordHash) ? user : null;
        }
    }
}