using ContactManagementApp.WebUI.Models;
using ContactManagementApp.WebUI.Repositories;

namespace ContactManagementApp.WebUI.Services
{

    public interface IFollowUpService
    {
        Task<List<FollowUp>> GetByContactIdAsync(int contactId);
        Task<List<FollowUp>> GetOpenAsync(int? userId);
        Task<FollowUp?> GetByIdAsync(int id);
        Task CreateAsync(FollowUp followUp);
        Task UpdateAsync(FollowUp followUp);
        Task ToggleStatusAsync(int id);
        Task DeleteAsync(int id);
    }

    public class FollowUpService : IFollowUpService
    {
        private readonly IFollowUpRepository _repo;
        public FollowUpService(IFollowUpRepository repo) => _repo = repo;

        public Task<List<FollowUp>> GetByContactIdAsync(int contactId) =>
            _repo.GetByContactIdAsync(contactId);

        public Task<List<FollowUp>> GetOpenAsync(int? userId) =>
            _repo.GetOpenAsync(userId);

        public Task<FollowUp?> GetByIdAsync(int id) =>
            _repo.GetByIdAsync(id);

        public async Task CreateAsync(FollowUp followUp)
        {
            followUp.Status = "Open";
            followUp.CreatedAt = DateTime.UtcNow;
            await _repo.AddAsync(followUp);
        }

        public Task UpdateAsync(FollowUp followUp) => _repo.UpdateAsync(followUp);

        public async Task ToggleStatusAsync(int id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return;
            item.Status = item.Status == "Open" ? "Handled" : "Open";
            await _repo.UpdateAsync(item);
        }

        public Task DeleteAsync(int id) => _repo.DeleteAsync(id);
    }
}