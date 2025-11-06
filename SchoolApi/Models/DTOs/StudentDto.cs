namespace SchoolApi.Models.DTOs
{
    public class StudentDto
    {
        public int StudentId { get; set; }
        public string Name { get; set; } = "";
        public string RollNo { get; set; } = "";
        public int? ClassId { get; set; }
        public string? Gender { get; set; }
        public DateTime? Dob { get; set; }
        public string? Address { get; set; }
    }
}
