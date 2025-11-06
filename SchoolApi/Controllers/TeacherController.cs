using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolApi.Infrastructure.Interfaces;
using SchoolApi.Models.Entities;

namespace SchoolApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherController : ControllerBase
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ILogger<TeacherController> logger;
        private readonly IMapper mapper;
        private readonly ILogService logService;

        public TeacherController(IUnitOfWork unitOfWork, IMapper mapper,ILogService logService)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
            this.logService = logService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var teachers = await unitOfWork.Repository<TeacherEntity>().GetAllAsync();
            if (teachers == null || !teachers.Any())
            {
                return NoContent(); // 204 — request succeeded but no content
            }
            return Ok(teachers);
        }
    }
}
