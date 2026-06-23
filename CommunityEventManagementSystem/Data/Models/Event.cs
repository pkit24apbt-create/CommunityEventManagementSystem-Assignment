using System.ComponentModel.DataAnnotations;
using System.Diagnostics;

namespace CommunityEventManagementSystem.Data.Models
{
    public class Event
    {
        [Key]
        public int EventId { get; set; }


        [Required]
        [StringLength(100)]
        public string EventName { get; set; } = string.Empty;



        [Required]
        public DateTime EventDate { get; set; }



        [Required]
        public TimeSpan EventTime { get; set; }



        [StringLength(500)]
        public string Description { get; set; } = string.Empty;



        // Venue Relationship

        public int VenueId { get; set; }

        public Venue? Venue { get; set; }



        // Many to Many Activity

        public ICollection<Activity> Activities { get; set; }
            = new List<Activity>();


        // Registration Relationship

        public ICollection<Registration> Registrations { get; set; }
            = new List<Registration>();
    }
}
