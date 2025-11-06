using AutoMapper;
using SchoolApi.Models.DTOs;
using SchoolApi.Models.Entities;

namespace SchoolApi.Profiles
{
    public class AutoMapperProfiles:Profile
    {

        public AutoMapperProfiles()
        {
            CreateMap<StudentEntity, StudentDto>().ReverseMap();
            CreateMap<ClassEntity, ClassDto>().ReverseMap();
            CreateMap<SubjectEntity, SubjectDto>().ReverseMap();
            CreateMap<TeacherEntity, TeacherDto>().ReverseMap();
            CreateMap<AssignSubjectTeacherEntity, AssignSubjectTeacherDto>().ReverseMap();
        }
    }
}
