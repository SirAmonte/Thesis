using ContactManagementApp.WebUI.Models;

namespace ContactManagementApp.WebUI.Repositories
{

    public interface IInteractionRepository
    {
        Task<List<Interaction>> GetByContactIdAsync(int contactId);
        Task<List<Interaction>> GetRecentAsync(int count, int? userId);
        Task<Interaction?> GetByIdAsync(int id);
        Task AddAsync(Interaction interaction);
        Task UpdateAsync(Interaction interaction);
        Task DeleteAsync(int id);
    }
}