using System.ComponentModel.DataAnnotations;

namespace CommunityEventManagementSystem.Data.Models
{
    public class Venue
    {
        [Key]
        public int VenueId { get; set; }

        [Required]
        [StringLength(150)]
        public string VenueName { get; set; } = string.Empty;

        [Required]
        public string Address { get; set; } = string.Empty;

        [Range(1, 50000)]
        public int Capacity { get; set; }

        // One Venue has many Events

        public ICollection<Event> Events { get; set; }  = new List<Event>();
    }
}
