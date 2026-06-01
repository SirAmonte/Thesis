using ContactManagementApp.WebUI.Services;
using ContactManagementApp.WebUI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ContactManagementApp.WebUI.Controllers
{

    [Authorize]
    public class DashboardController : Controller
    {
        private readonly IDashboardService _dashboardService;
        public DashboardController(IDashboardService dashboardService) => _dashboardService = dashboardService;

        public async Task<IActionResult> Index()
        {
            var isAdmin = User.IsInRole("Administrator");
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var data = await _dashboardService.GetDashboardDataAsync(isAdmin, userId);

            var vm = new DashboardViewModel
            {
                ClientCount = data.ClientCount,
                SupplierCount = data.SupplierCount,
                EmployeeCount = data.EmployeeCount,
                RecentInteractions = data.RecentInteractions,
                OpenFollowUps = data.OpenFollowUps
            };

            ViewData["Title"] = "Dashboard";
            return View(vm);
        }
    }
}