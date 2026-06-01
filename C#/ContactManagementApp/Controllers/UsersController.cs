using ContactManagementApp.WebUI.Services;
using ContactManagementApp.WebUI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ContactManagementApp.WebUI.Controllers
{

    [Authorize(Roles = "Administrator")]
    public class UsersController : Controller
    {
        private readonly IUserService _userService;
        public UsersController(IUserService userService) => _userService = userService;

        public async Task<IActionResult> Index()
        {
            var users = await _userService.GetAllAsync();
            ViewData["Title"] = "User Management";
            return View(new UserListViewModel { Users = users });
        }

        public IActionResult Create()
        {
            ViewData["Title"] = "Add User";
            return View(new UserFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserFormViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);
            if (string.IsNullOrWhiteSpace(vm.Password))
            {
                ModelState.AddModelError("Password", "Password is required for new users.");
                return View(vm);
            }

            await _userService.CreateAsync(vm.Username, vm.Email, vm.Password!, vm.Role);
            TempData["Success"] = "User created successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> EditRole(int id)
        {
            var user = await _userService.GetByIdAsync(id);
            if (user == null) return NotFound();

            var vm = new UserFormViewModel
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                Role = user.Role
            };

            ViewData["Title"] = "Edit Role";
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditRole(int id, UserFormViewModel vm)
        {
            await _userService.UpdateRoleAsync(id, vm.Role);
            TempData["Success"] = "Role updated.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _userService.DeleteAsync(id);
            TempData["Success"] = "User deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}