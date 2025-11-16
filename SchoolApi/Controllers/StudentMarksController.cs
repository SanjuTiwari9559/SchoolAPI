using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolApi.Infrastructure.Interfaces;

namespace SchoolApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentMarksController : ControllerBase
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;
        public StudentMarksController(IUnitOfWork unitOfWork,IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;   
        }
    
        [HttpGet("report")]
        public async Task<IActionResult> GetStudentMarksReport()
        {
            var report = await unitOfWork.GetStudentMarksReportAsync();
            return Ok(report);
        }

    }
}
