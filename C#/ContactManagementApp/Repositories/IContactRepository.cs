using ContactManagementApp.WebUI.Models;

namespace ContactManagementApp.WebUI.Repositories
{

    public interface IContactRepository
    {
        Task<List<Contact>> GetAllAsync();
        Task<List<Contact>> GetByCreatorAsync(int userId);
        Task<List<Contact>> GetFilteredAsync(string? search, string? type, int? userId);
        Task<Contact?> GetByIdAsync(int id);
        Task AddAsync(Contact contact);
        Task UpdateAsync(Contact contact);
        Task DeleteAsync(int id);
    }
}