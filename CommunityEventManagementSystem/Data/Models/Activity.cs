using System.ComponentModel.DataAnnotations;

namespace CommunityEventManagementSystem.Data.Models
{
    public class Activity
    {
        [Key]
        public int ActivityId { get; set; }




        [Required]
        [StringLength(100)]
        public string ActivityName { get; set; } = string.Empty;




        [StringLength(300)]
        public string Description { get; set; } = string.Empty;



        // Many-to-Many

        public ICollection<Event> Events { get; set; }

            = new List<Event>();


    }
}
