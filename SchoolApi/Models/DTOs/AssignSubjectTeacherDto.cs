namespace SchoolApi.Models.DTOs
{
    public class AssignSubjectTeacherDto
    {
        public int Id { get; set; }
        public int TeacherId { get; set; }
        public int SubjectId { get; set; }
        public int ClassId { get; set; }
        public DateTime CreatedDate { get; set; }
        public string TeacherName { get; set; }
        public string SubjectName { get; set; }
        public string ClassName { get; set; }
    }
}
