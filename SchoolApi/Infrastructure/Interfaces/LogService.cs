using SchoolApi.Models.Entities;

namespace SchoolApi.Infrastructure.Interfaces
{
    public class LogService:ILogService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<LogService> _logger;
        public LogService(IUnitOfWork unitOfWork, ILogger<LogService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger= logger;
        }
        public async Task LogErrorAsync(Exception ex, string? requestPath = null, string? user = null)
        {
            try
            {
                _logger.LogError(ex, "Unhandled Exception at {Path}", requestPath ?? "Unknown");

                var repo = _unitOfWork.Repository<LogEntry>();
                await repo.AddAsync(new LogEntry
                {
                    Level = "Error",
                    Message = ex.Message,
                    StackTrace = ex.StackTrace,
                    Source = ex.Source,
                    RequestPath = requestPath,
                    User = user,
                    Timestamp = DateTime.UtcNow
                });
                await _unitOfWork.SaveAsync();
            }
            catch (Exception loggingEx)
            {
                _logger.LogCritical(loggingEx, "Failed to write error log to database.");
            }
        }
        public async Task LogInfoAsync(string message, string? source = null)
        {
            try
            {
                var repo = _unitOfWork.Repository<LogEntry>();
                await repo.AddAsync(new LogEntry
                {
                    Level = "Info",
                    Message = message,
                    Source = source,
                    Timestamp = DateTime.UtcNow
                });
                await _unitOfWork.SaveAsync();
            }
            catch (Exception loggingEx)
            {
                _logger.LogWarning(loggingEx, "Failed to write info log to database.");
            }
        }


    }
}
