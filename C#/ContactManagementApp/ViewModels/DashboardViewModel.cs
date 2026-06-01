using ContactManagementApp.WebUI.Services;

namespace ContactManagementApp.WebUI.ViewModels
{

    public class DashboardViewModel
    {
        public int ClientCount { get; set; }
        public int SupplierCount { get; set; }
        public int EmployeeCount { get; set; }
        public int TotalContacts => ClientCount + SupplierCount + EmployeeCount;
        public List<RecentInteractionItem> RecentInteractions { get; set; } = new();
        public List<OpenFollowUpItem> OpenFollowUps { get; set; } = new();
    }
}