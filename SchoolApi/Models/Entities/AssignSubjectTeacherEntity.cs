using System.ComponentModel.DataAnnotations;

namespace SchoolApi.Models.Entities
{
    public class AssignSubjectTeacherEntity
    {
        [Key]
        public int  id { get; set; }
        public int TeacherId { get; set; }
        public int SubjectId { get; set; }
        public int ClassId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;

    }
}
