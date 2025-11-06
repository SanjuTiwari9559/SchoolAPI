using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolApi.Models.Entities
{
    [Table("Students")]
    public class StudentEntity
    {
        [Key]
        public int StudentId { get; set; }
        public string Name { get; set; } = "";
        public string RollNo { get; set; } = "";
        public int? ClassId { get; set; }
        public string? Gender { get; set; }
        public DateTime? Dob { get; set; }
        public string? Address { get; set; }
        public DateTime? AdmissionDate { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
