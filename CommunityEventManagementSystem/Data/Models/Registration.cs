using System.ComponentModel.DataAnnotations;

namespace CommunityEventManagementSystem.Data.Models
{
    public class Registration
    {
        [Key]
        public int RegistrationId { get; set; }

        // Event FK

        public int EventId { get; set; }

        public Event? Event { get; set; }

        // Participant FK

        public int ParticipantId { get; set; }

        public Participant? Participant { get; set; }

        public DateTime RegistrationDate { get; set; }


        [Required]
        public string Status { get; set; } = "Registered";


    }
}
