using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace SchoolApi.Models.Entities
{
    public class StudentMarks
    {
        [Key]
        public int MarksId { get; set; }
        public int StudentId { get; set; }
        public int SubjectId { get; set; }  // Foreign Key → Subjects table
        public string ExamType { get; set; } = string.Empty;  // e.g. "Midterm", "Final"

        public decimal MarksObtained { get; set; }

        [Required]
        public decimal TotalMarks { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // 🔗 Navigation properties
        [ForeignKey(nameof(StudentId))]
        public StudentEntity? Student { get; set; }

        [ForeignKey(nameof(SubjectId))]
        public SubjectEntity? Subject { get; set; }
    }
}
