using ContactManagementApp.WebUI.Data;
using ContactManagementApp.WebUI.Models;
using Microsoft.EntityFrameworkCore;

namespace ContactManagementApp.WebUI.Repositories
{

    public class FollowUpRepository : IFollowUpRepository
    {
        private readonly AppDbContext _db;
        public FollowUpRepository(AppDbContext db) => _db = db;

        public async Task<List<FollowUp>> GetByContactIdAsync(int contactId) =>
            await _db.FollowUps
                .Include(f => f.AssignedUser)
                .Where(f => f.ContactId == contactId)
                .OrderBy(f => f.DueDate)
                .ToListAsync();

        public async Task<List<FollowUp>> GetOpenAsync(int? userId)
        {
            var query = _db.FollowUps
                .Include(f => f.Contact)
                .Include(f => f.AssignedUser)
                .Where(f => f.Status == "Open")
                .AsQueryable();

            if (userId.HasValue)
                query = query.Where(f => f.Contact.CreatedBy == userId.Value);

            return await query.OrderBy(f => f.DueDate).ToListAsync();
        }

        public async Task<FollowUp?> GetByIdAsync(int id) =>
            await _db.FollowUps.Include(f => f.Contact).FirstOrDefaultAsync(f => f.Id == id);

        public async Task AddAsync(FollowUp followUp)
        {
            _db.FollowUps.Add(followUp);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(FollowUp followUp)
        {
            _db.FollowUps.Update(followUp);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var item = await _db.FollowUps.FindAsync(id);
            if (item != null)
            {
                _db.FollowUps.Remove(item);
                await _db.SaveChangesAsync();
            }
        }
    }
}