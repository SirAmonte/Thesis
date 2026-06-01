using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ContactManagementApp.WebUI.ViewModels
{

    public class UserFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Username is required")]
        [MaxLength(100)]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;

        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        [Required(ErrorMessage = "Role is required")]
        public string Role { get; set; } = "StandardUser";

        public List<SelectListItem> RoleOptions { get; } = new()
        {
            new SelectListItem("Administrator", "Administrator"),
            new SelectListItem("Standard User", "StandardUser")
        };
    }
}