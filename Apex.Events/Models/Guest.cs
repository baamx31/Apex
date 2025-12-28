using System.ComponentModel.DataAnnotations;

namespace Apex.Events.Models
{
    public class Guest
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public ICollection<GuestBooking> GuestBookings { get; set; } = new List<GuestBooking>();
    }
}
