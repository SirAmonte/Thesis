using ContactManagementApp.WebUI.Data;
using ContactManagementApp.WebUI.Models;
using Microsoft.EntityFrameworkCore;

namespace ContactManagementApp.WebUI.Repositories
{

    public class InteractionRepository : IInteractionRepository
    {
        private readonly AppDbContext _db;
        public InteractionRepository(AppDbContext db) => _db = db;

        public async Task<List<Interaction>> GetByContactIdAsync(int contactId) =>
            await _db.Interactions
                .Include(i => i.User)
                .Where(i => i.ContactId == contactId)
                .OrderByDescending(i => i.Date)
                .ToListAsync();

        public async Task<List<Interaction>> GetRecentAsync(int count, int? userId)
        {
            var query = _db.Interactions
                .Include(i => i.Contact)
                .Include(i => i.User)
                .AsQueryable();

            if (userId.HasValue)
                query = query.Where(i => i.Contact.CreatedBy == userId.Value);

            return await query.OrderByDescending(i => i.Date).Take(count).ToListAsync();
        }

        public async Task<Interaction?> GetByIdAsync(int id) =>
            await _db.Interactions.FindAsync(id);

        public async Task AddAsync(Interaction interaction)
        {
            _db.Interactions.Add(interaction);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(Interaction interaction)
        {
            _db.Interactions.Update(interaction);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var item = await _db.Interactions.FindAsync(id);
            if (item != null)
            {
                _db.Interactions.Remove(item);
                await _db.SaveChangesAsync();
            }
        }
    }
}