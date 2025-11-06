namespace SchoolApi.Models.DTOs
{
    public class TeacherDto
    {
        public int TeacherId { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public DateTime JoiningDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
