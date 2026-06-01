using ContactManagementApp.WebUI.Models;
using ContactManagementApp.WebUI.Repositories;

namespace ContactManagementApp.WebUI.Services
{

    public interface IInteractionService
    {
        Task<List<Interaction>> GetByContactIdAsync(int contactId);
        Task<List<Interaction>> GetRecentAsync(int count, int? userId);
        Task<Interaction?> GetByIdAsync(int id);
        Task CreateAsync(Interaction interaction);
        Task UpdateAsync(Interaction interaction);
        Task DeleteAsync(int id);
    }

    public class InteractionService : IInteractionService
    {
        private readonly IInteractionRepository _repo;
        public InteractionService(IInteractionRepository repo) => _repo = repo;

        public Task<List<Interaction>> GetByContactIdAsync(int contactId) =>
            _repo.GetByContactIdAsync(contactId);

        public Task<List<Interaction>> GetRecentAsync(int count, int? userId) =>
            _repo.GetRecentAsync(count, userId);

        public Task<Interaction?> GetByIdAsync(int id) =>
            _repo.GetByIdAsync(id);

        public async Task CreateAsync(Interaction interaction)
        {
            interaction.CreatedAt = DateTime.UtcNow;
            await _repo.AddAsync(interaction);
        }

        public Task UpdateAsync(Interaction interaction) => _repo.UpdateAsync(interaction);

        public Task DeleteAsync(int id) => _repo.DeleteAsync(id);
    }
}