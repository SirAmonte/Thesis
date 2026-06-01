using ContactManagementApp.WebUI.Models;

namespace ContactManagementApp.WebUI.Repositories
{

    public interface IFollowUpRepository
    {
        Task<List<FollowUp>> GetByContactIdAsync(int contactId);
        Task<List<FollowUp>> GetOpenAsync(int? userId);
        Task<FollowUp?> GetByIdAsync(int id);
        Task AddAsync(FollowUp followUp);
        Task UpdateAsync(FollowUp followUp);
        Task DeleteAsync(int id);
    }
}