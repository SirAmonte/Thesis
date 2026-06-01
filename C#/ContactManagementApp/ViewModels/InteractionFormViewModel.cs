using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ContactManagementApp.WebUI.ViewModels
{

    public class InteractionFormViewModel
    {
        public int Id { get; set; }
        public int ContactId { get; set; }

        [Required(ErrorMessage = "Type is required")]
        [Display(Name = "Interaction Type")]
        public string Type { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Date is required")]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.Today;

        [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
        public List<SelectListItem> TypeOptions { get; } = new()
        {
            new SelectListItem("Phone", "Phone"),
            new SelectListItem("Email", "Email"),
            new SelectListItem("Meeting", "Meeting")
        };
    }
}