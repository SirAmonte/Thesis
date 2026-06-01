using ContactManagementApp.WebUI.Data;
using ContactManagementApp.WebUI.Models;
using Microsoft.EntityFrameworkCore;

namespace ContactManagementApp.WebUI.Repositories
{

    public class ContactRepository : IContactRepository
    {
        private readonly AppDbContext _db;
        public ContactRepository(AppDbContext db) => _db = db;

        public async Task<List<Contact>> GetAllAsync() =>
            await _db.Contacts.Include(c => c.Creator).OrderByDescending(c => c.CreatedAt).ToListAsync();

        public async Task<List<Contact>> GetByCreatorAsync(int userId) =>
            await _db.Contacts.Include(c => c.Creator)
                .Where(c => c.CreatedBy == userId)
                .OrderByDescending(c => c.CreatedAt).ToListAsync();

        public async Task<List<Contact>> GetFilteredAsync(string? search, string? type, int? userId)
        {
            var query = _db.Contacts.Include(c => c.Creator).AsQueryable();

            if (userId.HasValue)
                query = query.Where(c => c.CreatedBy == userId.Value);

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(c =>
                    c.FirstName.Contains(search) ||
                    c.LastName.Contains(search) ||
                    c.Email.Contains(search));

            if (!string.IsNullOrWhiteSpace(type))
                query = query.Where(c => c.Type == type);

            return await query.OrderByDescending(c => c.CreatedAt).ToListAsync();
        }

        public async Task<Contact?> GetByIdAsync(int id) =>
            await _db.Contacts.Include(c => c.Creator).FirstOrDefaultAsync(c => c.Id == id);

        public async Task AddAsync(Contact contact)
        {
            _db.Contacts.Add(contact);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(Contact contact)
        {
            _db.Contacts.Update(contact);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var contact = await _db.Contacts.FindAsync(id);
            if (contact != null)
            {
                _db.Contacts.Remove(contact);
                await _db.SaveChangesAsync();
            }
        }
    }
}
