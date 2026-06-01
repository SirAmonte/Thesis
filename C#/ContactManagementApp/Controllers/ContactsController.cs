using ContactManagementApp.WebUI.Models;
using ContactManagementApp.WebUI.Services;
using ContactManagementApp.WebUI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace ContactManagementApp.WebUI.Controllers
{

    [Authorize]
    public class ContactsController : Controller
    {
        private readonly IContactService _contactService;
        private readonly IInteractionService _interactionService;
        private readonly IFollowUpService _followUpService;
        private readonly IUserService _userService;
        private readonly IGeocodingService _geocodingService;

        public ContactsController(
            IContactService contactService,
            IInteractionService interactionService,
            IFollowUpService followUpService,
            IUserService userService,
            IGeocodingService geocodingService)
        {
            _contactService = contactService;
            _interactionService = interactionService;
            _followUpService = followUpService;
            _userService = userService;
            _geocodingService = geocodingService;
        }

        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        private bool IsAdmin => User.IsInRole("Administrator");

        public async Task<IActionResult> Index(string? search, string? type)
        {
            int? scopeUserId = IsAdmin ? null : CurrentUserId;
            var contacts = await _contactService.GetFilteredAsync(search, type, scopeUserId);

            var vm = new ContactListViewModel
            {
                Contacts = contacts,
                SearchTerm = search,
                TypeFilter = type
            };

            ViewData["Title"] = "Contacts";
            return View(vm);
        }

        public async Task<IActionResult> Detail(int id)
        {
            var contact = await _contactService.GetByIdAsync(id);
            if (contact == null) return NotFound();
            if (!IsAdmin && contact.CreatedBy != CurrentUserId) return Forbid();

            var interactions = await _interactionService.GetByContactIdAsync(id);
            var followUps = await _followUpService.GetByContactIdAsync(id);
            var users = await _userService.GetAllAsync();

            var vm = new ContactDetailViewModel
            {
                Contact = contact,
                Interactions = interactions,
                FollowUps = followUps,
                NewInteraction = new InteractionFormViewModel { ContactId = id },
                NewFollowUp = new FollowUpFormViewModel
                {
                    ContactId = id,
                    AssignedTo = CurrentUserId,
                    UserOptions = users.Select(u => new SelectListItem(u.Username, u.Id.ToString())).ToList()
                },
                UserOptions = users.Select(u => new SelectListItem(u.Username, u.Id.ToString())).ToList()
            };

            ViewData["Title"] = $"{contact.FirstName} {contact.LastName}";
            return View(vm);
        }

        public IActionResult Create()
        {
            ViewData["Title"] = "Add Contact";
            return View(new ContactFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ContactFormViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var contact = new Contact
            {
                FirstName = vm.FirstName,
                LastName = vm.LastName,
                Email = vm.Email,
                Phone = vm.Phone,
                Type = vm.Type,
                Address = vm.Address,
                City = vm.City,
                Notes = vm.Notes,
                CreatedBy = CurrentUserId
            };

            if (!string.IsNullOrWhiteSpace(contact.Address) && !string.IsNullOrWhiteSpace(contact.City))
            {
                var coords = await _geocodingService.GetCoordinatesAsync(contact.Address, contact.City);
                if (coords.HasValue)
                {
                    contact.Latitude = coords.Value.Latitude;
                    contact.Longitude = coords.Value.Longitude;
                }
            }

            await _contactService.CreateAsync(contact);
            TempData["Success"] = "Contact created successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var contact = await _contactService.GetByIdAsync(id);
            if (contact == null) return NotFound();
            if (!IsAdmin && contact.CreatedBy != CurrentUserId) return Forbid();

            var vm = new ContactFormViewModel
            {
                Id = contact.Id,
                FirstName = contact.FirstName,
                LastName = contact.LastName,
                Email = contact.Email,
                Phone = contact.Phone,
                Type = contact.Type,
                Address = contact.Address,
                City = contact.City,
                Notes = contact.Notes
            };

            ViewData["Title"] = "Edit Contact";
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ContactFormViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var contact = await _contactService.GetByIdAsync(id);
            if (contact == null) return NotFound();
            if (!IsAdmin && contact.CreatedBy != CurrentUserId) return Forbid();

            contact.FirstName = vm.FirstName;
            contact.LastName = vm.LastName;
            contact.Email = vm.Email;
            contact.Phone = vm.Phone;
            contact.Type = vm.Type;
            contact.Address = vm.Address;
            contact.City = vm.City;
            contact.Notes = vm.Notes;

            if (!string.IsNullOrWhiteSpace(contact.Address) && !string.IsNullOrWhiteSpace(contact.City))
            {
                var coords = await _geocodingService.GetCoordinatesAsync(contact.Address, contact.City);
                if (coords.HasValue)
                {
                    contact.Latitude = coords.Value.Latitude;
                    contact.Longitude = coords.Value.Longitude;
                }
            }

            await _contactService.UpdateAsync(contact);
            TempData["Success"] = "Contact updated successfully.";
            return RedirectToAction(nameof(Detail), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var contact = await _contactService.GetByIdAsync(id);
            if (contact == null) return NotFound();
            if (!IsAdmin && contact.CreatedBy != CurrentUserId) return Forbid();

            await _contactService.DeleteAsync(id);
            TempData["Success"] = "Contact deleted.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Export(string? search, string? type)
        {
            int? scopeUserId = IsAdmin ? null : CurrentUserId;
            var bytes = await _contactService.ExportToExcelAsync(search, type, scopeUserId);
            var fileName = $"Contacts_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
    }
}