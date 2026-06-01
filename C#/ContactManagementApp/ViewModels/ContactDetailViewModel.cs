using ContactManagementApp.WebUI.Models;

namespace ContactManagementApp.WebUI.ViewModels
{

    public class ContactDetailViewModel
    {
        public Contact Contact { get; set; } = null!;
        public List<Interaction> Interactions { get; set; } = new();
        public List<FollowUp> FollowUps { get; set; } = new();
        public InteractionFormViewModel NewInteraction { get; set; } = new();
        public FollowUpFormViewModel NewFollowUp { get; set; } = new();
        public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> UserOptions { get; set; } = new();
    }
}