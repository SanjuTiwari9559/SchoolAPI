using System.ComponentModel.DataAnnotations;

namespace SchoolApi.Models.Entities
{
    public class ClassEntity
    {
        [Key]
        public int ClassId { get; set; }

        public string ClassName { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
