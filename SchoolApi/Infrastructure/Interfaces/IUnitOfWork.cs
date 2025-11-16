using SchoolApi.Models.DTOs;

namespace SchoolApi.Infrastructure.Interfaces
{
    public interface IUnitOfWork: IDisposable
    {
        IGenericRepository<T> Repository<T>() where T : class;
        Task<int> SaveAsync();
        Task<IEnumerable<AssignSubjectTeacherDto>> GetAssignedSubjectTeacherDetailsAsync();
        Task<IEnumerable<StudentMarksDto>> GetStudentMarksReportAsync();
    }
}
