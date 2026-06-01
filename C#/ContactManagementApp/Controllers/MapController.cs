using ContactManagementApp.WebUI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ContactManagementApp.WebUI.Controllers
{

    [Authorize]
    public class MapController : Controller
    {
        private readonly IContactService _contactService;
        private readonly IGeocodingService _geocodingService;

        public MapController(IContactService contactService, IGeocodingService geocodingService)
        {
            _contactService = contactService;
            _geocodingService = geocodingService;

        }

        public async Task<IActionResult> Index()
        {
            var contacts = await _contactService.GetFilteredAsync(null, null, null);
            var mappedContacts = contacts.Where(c => c.Latitude.HasValue && c.Longitude.HasValue).ToList();

            ViewData["Title"] = "Map";
            return View(mappedContacts);
        }

        [HttpGet]
        public async Task<IActionResult> SearchAddress(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
            {
                return BadRequest();
            }

            var coords = await _geocodingService.GetCoordinatesAsync(address, "");

            if (!coords.HasValue)
            {
                return NotFound();
            }

            return Json(new
            {
                latitude = coords.Value.Latitude,
                longitude = coords.Value.Longitude
            });
        }
    }
}