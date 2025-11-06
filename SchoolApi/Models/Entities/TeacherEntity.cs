using System.ComponentModel.DataAnnotations;

namespace SchoolApi.Models.Entities
{
    public class TeacherEntity
    {
        [Key]
        public int TeacherId { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public DateTime JoiningDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

    }
}
