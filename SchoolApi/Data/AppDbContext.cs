using Microsoft.EntityFrameworkCore;
using SchoolApi.Models.DTOs;
using SchoolApi.Models.Entities;

namespace SchoolApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
        //public DbSet<ClassEntity> Classes => Set<ClassEntity>();
        public DbSet<StudentEntity> Students => Set<StudentEntity>();
        public DbSet<ClassEntity> classes => Set<ClassEntity>();
        public DbSet<SubjectEntity> subjects => Set<SubjectEntity>();
        public DbSet<AssignSubjectTeacherEntity> assignSubjectTeacherEntities => Set<AssignSubjectTeacherEntity>();
        public DbSet<AssignSubjectTeacherDto> AssignSubjectTeacherDto { get; set; }
        //public DbSet<TeacherEntity> Teachers => Set<TeacherEntity>();
        //public DbSet<SubjectEntity> Subjects => Set<SubjectEntity>();
        //public DbSet<StudentMarksEntity> StudentMarks => Set<StudentMarksEntity>();
        //public DbSet<StudentAttendanceEntity> StudentAttendance => Set<StudentAttendanceEntity>();
        public DbSet<LogEntry> Logs => Set<LogEntry>();
        public DbSet<UserEntity> Users => Set<UserEntity>();
        public DbSet<StudentMarks> StudentMarks =>Set<StudentMarks>();

            
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<StudentEntity>().ToTable("Students");
            modelBuilder.Entity<ClassEntity>().ToTable("Classes");
            modelBuilder.Entity<SubjectEntity>().ToTable("Subjects");
            modelBuilder.Entity<AssignSubjectTeacherEntity>().ToTable("Assign_Subject_Teacher");
            modelBuilder.Entity<UserEntity>().ToTable("Users");
            modelBuilder.Entity<StudentMarks>().ToTable("StudentMarks");
            //modelBuilder.Entity<TeacherEntity>().ToTable("Teachers");
            //modelBuilder.Entity<SubjectEntity>().ToTable("Subjects");
            //modelBuilder.Entity<StudentMarksEntity>().ToTable("StudentMarks");
            //modelBuilder.Entity<StudentAttendanceEntity>().ToTable("StudentAttendance");
            modelBuilder.Entity<LogEntry>().ToTable("Logs");
            modelBuilder.Entity<AssignSubjectTeacherDto>().HasNoKey();
        }

    }
}