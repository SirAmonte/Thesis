using ContactManagementApp.WebUI.Models;
using ContactManagementApp.WebUI.Services;
using ContactManagementApp.WebUI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ContactManagementApp.WebUI.Controllers
{

    [Authorize]
    public class InteractionsController : Controller
    {
        private readonly IInteractionService _interactionService;
        private readonly IContactService _contactService;

        public InteractionsController(IInteractionService interactionService, IContactService contactService)
        {
            _interactionService = interactionService;
            _contactService = contactService;
        }

        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        private bool IsAdmin => User.IsInRole("Administrator");

        [HttpGet]
        public IActionResult Create(int contactId)
        {
            var vm = new InteractionFormViewModel { ContactId = contactId, Date = DateTime.Today };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(InteractionFormViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var contact = await _contactService.GetByIdAsync(vm.ContactId);
            if (contact == null) return NotFound();
            if (!IsAdmin && contact.CreatedBy != CurrentUserId) return Forbid();

            var interaction = new Interaction
            {
                ContactId = vm.ContactId,
                UserId = CurrentUserId,
                Type = vm.Type,
                Description = vm.Description,
                Date = vm.Date
            };

            await _interactionService.CreateAsync(interaction);
            TempData["Success"] = "Interaction added.";
            return RedirectToAction("Detail", "Contacts", new { id = vm.ContactId });
        }



        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var interaction = await _interactionService.GetByIdAsync(id);
            if (interaction == null) return NotFound();

            var contact = await _contactService.GetByIdAsync(interaction.ContactId);
            if (contact == null) return NotFound();
            if (!IsAdmin && contact.CreatedBy != CurrentUserId) return Forbid();

            var vm = new InteractionFormViewModel
            {
                Id = interaction.Id,
                ContactId = interaction.ContactId,
                Type = interaction.Type,
                Description = interaction.Description,
                Date = interaction.Date
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, InteractionFormViewModel vm)
        {
            if (id != vm.Id) return BadRequest();
            if (!ModelState.IsValid) return View(vm);

            var interaction = await _interactionService.GetByIdAsync(id);
            if (interaction == null) return NotFound();

            var contact = await _contactService.GetByIdAsync(interaction.ContactId);
            if (contact == null) return NotFound();
            if (!IsAdmin && contact.CreatedBy != CurrentUserId) return Forbid();

            interaction.Type = vm.Type;
            interaction.Description = vm.Description;
            interaction.Date = vm.Date;

            await _interactionService.UpdateAsync(interaction);
            TempData["Success"] = "Interaction updated.";
            return RedirectToAction("Detail", "Contacts", new { id = interaction.ContactId });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int contactId)
        {
            await _interactionService.DeleteAsync(id);
            TempData["Success"] = "Interaction deleted.";
            return RedirectToAction("Detail", "Contacts", new { id = contactId });
        }
    }
}