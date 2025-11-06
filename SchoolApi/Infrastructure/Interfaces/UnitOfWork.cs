using Microsoft.EntityFrameworkCore;
using SchoolApi.Data;
using SchoolApi.Models.DTOs;
using SchoolApi.Models.Entities;

namespace SchoolApi.Infrastructure.Interfaces
{
    public class UnitOfWork:IUnitOfWork
    {
        private readonly AppDbContext _context;
        private readonly Dictionary<Type, object> _repositories = new();
        public UnitOfWork(AppDbContext context) => _context = context;
        public IGenericRepository<T> Repository<T>() where T : class
        {
            if (_repositories.ContainsKey(typeof(T)))
                return (IGenericRepository<T>)_repositories[typeof(T)];

            var repo = new GenericRepository<T>(_context);
            _repositories.Add(typeof(T), repo);
            return repo;
        }
        public async Task<int> SaveAsync() => await _context.SaveChangesAsync();

        public void Dispose() => _context.Dispose();
        public async Task<IEnumerable<AssignSubjectTeacherDto>> GetAssignedSubjectTeacherDetailsAsync()
        {
            return await _context.Set<AssignSubjectTeacherDto>()
                .FromSqlRaw("EXEC Get_Assigned_Subject_Teacher_Details")
                .ToListAsync();
        }
    }
}
