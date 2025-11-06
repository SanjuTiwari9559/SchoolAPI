namespace SchoolApi.Models.Entities
{
    public class LogEntry
    {
        public int Id { get; set; }                     // Primary key
        public string? Level { get; set; }              // Error level (e.g., "Error", "Warning")
        public string? Message { get; set; }            // Error message
        public string? StackTrace { get; set; }         // Stack trace if any
        public string? Source { get; set; }             // Source of exception (e.g., class name)
        public string? RequestPath { get; set; }        // API endpoint path that failed
        public string? User { get; set; }               // Current logged-in user (if available)
        public DateTime Timestamp { get; set; }
    }
}
