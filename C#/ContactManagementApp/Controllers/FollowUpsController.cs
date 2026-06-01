using ContactManagementApp.WebUI.Models;
using ContactManagementApp.WebUI.Services;
using ContactManagementApp.WebUI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ContactManagementApp.WebUI.Controllers
{

    [Authorize]
    public class FollowUpsController : Controller
    {
        private readonly IFollowUpService _followUpService;
        private readonly IContactService _contactService;
        private readonly IUserService _userService;

        public FollowUpsController(
            IFollowUpService followUpService,
            IContactService contactService,
            IUserService userService)
        {
            _followUpService = followUpService;
            _contactService = contactService;
            _userService = userService;
        }

        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        private bool IsAdmin => User.IsInRole("Administrator");

        [HttpGet]
        public async Task<IActionResult> Create(int contactId)
        {
            var users = await _userService.GetAllAsync();
            var vm = new FollowUpFormViewModel
            {
                ContactId = contactId,
                DueDate = DateTime.Today.AddDays(7),
                AssignedTo = CurrentUserId,
                UserOptions = users.Select(u => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem(u.Username, u.Id.ToString())).ToList()
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FollowUpFormViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                var users = await _userService.GetAllAsync();
                vm.UserOptions = users.Select(u => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem(u.Username, u.Id.ToString())).ToList();
                return View(vm);
            }

            var contact = await _contactService.GetByIdAsync(vm.ContactId);
            if (contact == null) return NotFound();
            if (!IsAdmin && contact.CreatedBy != CurrentUserId) return Forbid();

            int assignedTo = IsAdmin && vm.AssignedTo.HasValue ? vm.AssignedTo.Value : CurrentUserId;

            var followUp = new FollowUp
            {
                ContactId = vm.ContactId,
                AssignedTo = assignedTo,
                Description = vm.Description,
                DueDate = vm.DueDate
            };

            await _followUpService.CreateAsync(followUp);
            TempData["Success"] = "Follow-up added.";
            return RedirectToAction("Detail", "Contacts", new { id = vm.ContactId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id, int contactId)
        {
            await _followUpService.ToggleStatusAsync(id);
            return RedirectToAction("Detail", "Contacts", new { id = contactId });
        }



        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var followUp = await _followUpService.GetByIdAsync(id);
            if (followUp == null) return NotFound();

            var contact = await _contactService.GetByIdAsync(followUp.ContactId);
            if (contact == null) return NotFound();
            if (!IsAdmin && contact.CreatedBy != CurrentUserId) return Forbid();

            var users = await _userService.GetAllAsync();
            var vm = new FollowUpFormViewModel
            {
                Id = followUp.Id,
                ContactId = followUp.ContactId,
                Description = followUp.Description,
                DueDate = followUp.DueDate,
                AssignedTo = followUp.AssignedTo,
                UserOptions = users.Select(u => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem(u.Username, u.Id.ToString())).ToList()
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, FollowUpFormViewModel vm)
        {
            if (id != vm.Id) return BadRequest();

            if (!ModelState.IsValid)
            {
                var users = await _userService.GetAllAsync();
                vm.UserOptions = users.Select(u => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem(u.Username, u.Id.ToString())).ToList();
                return View(vm);
            }

            var followUp = await _followUpService.GetByIdAsync(id);
            if (followUp == null) return NotFound();

            var contact = await _contactService.GetByIdAsync(followUp.ContactId);
            if (contact == null) return NotFound();
            if (!IsAdmin && contact.CreatedBy != CurrentUserId) return Forbid();

            int assignedTo = IsAdmin && vm.AssignedTo.HasValue ? vm.AssignedTo.Value : CurrentUserId;

            followUp.Description = vm.Description;
            followUp.DueDate = vm.DueDate;
            followUp.AssignedTo = assignedTo;

            await _followUpService.UpdateAsync(followUp);
            TempData["Success"] = "Follow-up updated.";
            return RedirectToAction("Detail", "Contacts", new { id = followUp.ContactId });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int contactId)
        {
            await _followUpService.DeleteAsync(id);
            TempData["Success"] = "Follow-up deleted.";
            return RedirectToAction("Detail", "Contacts", new { id = contactId });
        }
    }
}