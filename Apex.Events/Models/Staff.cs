using System.ComponentModel.DataAnnotations;

namespace Apex.Events.Models
{
    public class Staff
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        [MaxLength(20)]
        public string Role { get; set; } = "TeamLeader";

        // first aider flag for warning rule
        public bool IsFirstAider { get; set; }

        public ICollection<EventStaff> EventStaffs { get; set; } = new List<EventStaff>();
    }
}
