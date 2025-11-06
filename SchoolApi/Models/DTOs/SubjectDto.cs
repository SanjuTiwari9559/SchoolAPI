namespace SchoolApi.Models.DTOs
{
    public class SubjectDto
    {
        public int SubjectId { get; set; }
        public int ClassId { get; set; }
        public string SubjectName { get; set; }= string.Empty;
        public string Description { get; set; }=string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
