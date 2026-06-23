using System.ComponentModel.DataAnnotations;

namespace CommunityEventManagementSystem.Data.Models
{
    public class Participant
    {
        [Key]
        public int ParticipantId { get; set; }



        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;




        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;




        [Phone]
        public string PhoneNumber { get; set; } = string.Empty;




        public ICollection<Registration> Registrations { get; set; }

            = new List<Registration>();


    }
}
