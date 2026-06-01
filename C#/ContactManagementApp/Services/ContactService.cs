using ClosedXML.Excel;
using ContactManagementApp.WebUI.Models;
using ContactManagementApp.WebUI.Repositories;

namespace ContactManagementApp.WebUI.Services
{

    public interface IContactService
    {
        Task<List<Contact>> GetFilteredAsync(string? search, string? type, int? userId);
        Task<Contact?> GetByIdAsync(int id);
        Task CreateAsync(Contact contact);
        Task UpdateAsync(Contact contact);
        Task DeleteAsync(int id);
        Task<byte[]> ExportToExcelAsync(string? search, string? type, int? userId);
    }

    public class ContactService : IContactService
    {
        private readonly IContactRepository _repo;
        public ContactService(IContactRepository repo) => _repo = repo;

        public Task<List<Contact>> GetFilteredAsync(string? search, string? type, int? userId) =>
            _repo.GetFilteredAsync(search, type, userId);

        public Task<Contact?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);

        public async Task CreateAsync(Contact contact)
        {
            contact.CreatedAt = DateTime.UtcNow;
            await _repo.AddAsync(contact);
        }

        public Task UpdateAsync(Contact contact) => _repo.UpdateAsync(contact);
        public Task DeleteAsync(int id) => _repo.DeleteAsync(id);

        public async Task<byte[]> ExportToExcelAsync(string? search, string? type, int? userId)
        {
            var contacts = await _repo.GetFilteredAsync(search, type, userId);

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Contacts");

            ws.Cell(1, 1).Value = "Full Name";
            ws.Cell(1, 2).Value = "Email";
            ws.Cell(1, 3).Value = "Phone";
            ws.Cell(1, 4).Value = "Type";
            ws.Cell(1, 5).Value = "Created Date";

            var headerRow = ws.Row(1);
            headerRow.Style.Font.Bold = true;
            headerRow.Style.Fill.BackgroundColor = XLColor.FromHtml("#3b82f6");
            headerRow.Style.Font.FontColor = XLColor.White;

            for (int i = 0; i < contacts.Count; i++)
            {
                var c = contacts[i];
                ws.Cell(i + 2, 1).Value = $"{c.FirstName} {c.LastName}";
                ws.Cell(i + 2, 2).Value = c.Email;
                ws.Cell(i + 2, 3).Value = c.Phone;
                ws.Cell(i + 2, 4).Value = c.Type;
                ws.Cell(i + 2, 5).Value = c.CreatedAt.ToString("yyyy-MM-dd");
            }

            ws.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }
    }
}