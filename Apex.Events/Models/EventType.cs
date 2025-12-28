using System.ComponentModel.DataAnnotations;

namespace Apex.Events.Models
{
    public class EventType
    {
        [Key]
        [StringLength(3)]
        public string Id { get; set; } = string.Empty; 

        [Required]
        public string Name { get; set; } = string.Empty; 
    }
}
