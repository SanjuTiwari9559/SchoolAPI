namespace SchoolApi.Models.DTOs
{
    public class StudentMarksDto
    {
        public string StudentName { get; set; } = string.Empty;
        public string SubjectName { get; set; } = string.Empty;
        public decimal MarksObtained { get; set; }
        public decimal TotalMarks { get; set; }

    }
}
