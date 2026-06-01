using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContactManagementApp.WebUI.Models
{

    public class FollowUp
    {
        [Key]
        public int Id { get; set; }

        public int ContactId { get; set; }

        public int AssignedTo { get; set; }

        [Required]
        public string Description { get; set; } = string.Empty;

        public DateTime DueDate { get; set; }

        [Required, MaxLength(20)]
        public string Status { get; set; } = "Open";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey("ContactId")]
        public Contact Contact { get; set; } = null!;

        [ForeignKey("AssignedTo")]
        public User AssignedUser { get; set; } = null!;
    }
}