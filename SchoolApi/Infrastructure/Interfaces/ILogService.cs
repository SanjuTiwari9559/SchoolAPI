namespace SchoolApi.Infrastructure.Interfaces
{
    public interface ILogService
    {
        Task LogErrorAsync(Exception ex, string? requestPath = null, string? user = null);
        Task LogInfoAsync(string message, string? source = null);
    }
}
