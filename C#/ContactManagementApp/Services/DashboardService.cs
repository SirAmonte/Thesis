using ContactManagementApp.WebUI.Repositories;

namespace ContactManagementApp.WebUI.Services
{

    public interface IDashboardService
    {
        Task<DashboardData> GetDashboardDataAsync(bool isAdmin, int currentUserId);
    }

    public record DashboardData(
        int ClientCount,
        int SupplierCount,
        int EmployeeCount,
        List<RecentInteractionItem> RecentInteractions,
        List<OpenFollowUpItem> OpenFollowUps
    );

    public record RecentInteractionItem(
        int ContactId,
        string ContactName,
        string Type,
        string Description,
        DateTime Date
    );

    public record OpenFollowUpItem(
        int FollowUpId,
        int ContactId,
        string ContactName,
        string Description,
        DateTime DueDate
    );

    public class DashboardService : IDashboardService
    {
        private readonly IContactRepository _contacts;
        private readonly IInteractionRepository _interactions;
        private readonly IFollowUpRepository _followUps;

        public DashboardService(
            IContactRepository contacts,
            IInteractionRepository interactions,
            IFollowUpRepository followUps)
        {
            _contacts = contacts;
            _interactions = interactions;
            _followUps = followUps;
        }

        public async Task<DashboardData> GetDashboardDataAsync(bool isAdmin, int currentUserId)
        {
            int? scopeUserId = isAdmin ? null : currentUserId;

            var allContacts = isAdmin
                ? await _contacts.GetAllAsync()
                : await _contacts.GetByCreatorAsync(currentUserId);

            var clientCount = allContacts.Count(c => c.Type == "Client");
            var supplierCount = allContacts.Count(c => c.Type == "Supplier");
            var employeeCount = allContacts.Count(c => c.Type == "Employee");

            var recentRaw = await _interactions.GetRecentAsync(5, scopeUserId);
            var recentItems = recentRaw.Select(i => new RecentInteractionItem(
                i.ContactId,
                $"{i.Contact.FirstName} {i.Contact.LastName}",
                i.Type,
                i.Description,
                i.Date
            )).ToList();

            var openRaw = await _followUps.GetOpenAsync(scopeUserId);
            var openItems = openRaw.Select(f => new OpenFollowUpItem(
                f.Id,
                f.ContactId,
                $"{f.Contact.FirstName} {f.Contact.LastName}",
                f.Description,
                f.DueDate
            )).ToList();

            return new DashboardData(clientCount, supplierCount, employeeCount, recentItems, openItems);
        }
    }
}