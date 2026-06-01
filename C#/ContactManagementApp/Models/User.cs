using System.ComponentModel.DataAnnotations;

namespace ContactManagementApp.WebUI.Models
{

    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Username { get; set; } = string.Empty;

        [Required, MaxLength(200), EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Role { get; set; } = "StandardUser";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Contact> CreatedContacts { get; set; } = new List<Contact>();
        public ICollection<Interaction> Interactions { get; set; } = new List<Interaction>();
        public ICollection<FollowUp> AssignedFollowUps { get; set; } = new List<FollowUp>();
    }
}