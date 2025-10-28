using System.ComponentModel.DataAnnotations;

namespace DatingApp.Models
{
    public class AppUser
    {
        [Key]
        public string UserId { get; set; } = Guid.NewGuid().ToString();
        public required string  DisplayName { get; set; }
        public required string Email { get; set; }

    }
}
