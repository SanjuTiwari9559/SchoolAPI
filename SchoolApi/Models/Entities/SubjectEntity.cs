using System.ComponentModel.DataAnnotations;
using System.Data;

namespace SchoolApi.Models.Entities
{
    public class SubjectEntity
    {
        [Key]
      public int SubjectId { get; set; }
      public int ClassId { get; set; }
      public string SubjectName { get; set; }
      public string Description { get; set; }     
      public DateTime CreatedAt { get; set; } = DateTime.Now;

    }
}
