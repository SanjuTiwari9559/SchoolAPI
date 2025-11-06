using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolApi.Infrastructure.Interfaces;
using SchoolApi.Models.DTOs;
using SchoolApi.Models.Entities;

namespace SchoolApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubjectController : ControllerBase
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ILogService logService;
        private readonly IMapper mapper;
        private readonly ILogger<ClassController> logger;
        public SubjectController(IUnitOfWork unitOfWork, ILogService logService, IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.logService = logService;
            this.mapper = mapper;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var allSubject = await unitOfWork.Repository<SubjectEntity>().GetAllAsync();
                return Ok(new
                {
                    Success = true,
                    count = allSubject.Count(),
                    result = allSubject
                });
            }
            catch(Exception ex)
            {
                
                await logService.LogErrorAsync(ex, HttpContext.Request.Path);
                return StatusCode(500, new { success = false, error = ex.Message });
            }
        
        }
        [HttpGet("{id}")]
        public async Task<ActionResult> GetById(int id)
        {
            var subjectById = await unitOfWork.Repository<SubjectEntity>().GetByIdAsync(id);
            if (subjectById == null)
            {
                return NotFound(new
                {
                    Success=false,
                    SuccesMessage="Data Not Found"
                });
            }
            return Ok(new
            {
                Success = true,
                data = subjectById
            });

        }
        [HttpPost]
        public async Task<ActionResult> Create(SubjectDto subjectDto)
        {
            try
            {
                var subjectEntity = mapper.Map<SubjectEntity>(subjectDto);
                await unitOfWork.Repository<SubjectEntity>().AddAsync(subjectEntity);
                 await unitOfWork.SaveAsync();
                return Ok(subjectEntity);
            }
            catch(Exception ex)
            {
                await logService.LogErrorAsync(ex, HttpContext.Request.Path);
                return StatusCode(500, new { success = false, error = ex.Message });
            }
        }
        [HttpPut("{id}")]
        public async Task<IActionResult>Update(SubjectDto subjectDto,int id)
        {
            var subjectEntity = mapper.Map<SubjectEntity>(subjectDto);
             var exixtingSubject=await unitOfWork.Repository<SubjectEntity>().GetByIdAsync(id);
            if (exixtingSubject == null)
            {
                return NotFound(new
                {
                    Success = true,
                    SuccesMessage = "Data Not found"

                });
            }
            exixtingSubject.SubjectName = subjectEntity.SubjectName;
            exixtingSubject.ClassId = subjectEntity.ClassId;
            exixtingSubject.Description = subjectEntity.Description;
            unitOfWork.Repository<SubjectEntity>().Update(exixtingSubject);
            unitOfWork.SaveAsync();
            return Ok(exixtingSubject);
        }
        [HttpDelete("{id}")]
        public async  Task<IActionResult> Delete(int id)
        {
            var exixtingSubject = await unitOfWork.Repository<SubjectEntity>().GetByIdAsync(id);
            if(exixtingSubject ==null)
            {
                return Ok(new
                {
                    Success=false,
                    SuccessMessage="Data Not Found"
                });
            }
             unitOfWork.Repository<SubjectEntity>().Remove(exixtingSubject);
             await unitOfWork.SaveAsync();
            return Ok(new
            {
                Success=true,
                SuccessMessage="Data Deleted Successfully"
            });
        }

    }
}
