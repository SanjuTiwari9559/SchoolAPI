using System.ComponentModel.DataAnnotations;

namespace SchoolApi.Models.Entities
{
    public class UserEntity
    {
        [Key]
        public int UserId { get; set; }
        public string UserName { get; set; }=string.Empty;
        public string PasswordHash { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
