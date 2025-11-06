using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using SchoolApi.Infrastructure.Interfaces;
using SchoolApi.Models.DTOs;
using SchoolApi.Models.Entities;

namespace SchoolApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClassController : ControllerBase
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;
        private readonly ILogger<ClassController> logger;
        public ClassController(ILogger<ClassController> logger, IUnitOfWork unitOfWork, IMapper mapper)
        {
            this.logger = logger;
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;

        }
        [HttpGet]
        public  async Task<ActionResult> GetAll()
        {
            var class2=  await unitOfWork.Repository<ClassEntity>().GetAllAsync();
      
            return Ok(new
            {
                Success = true,
                count= class2.Count(),
                result= class2
            });
        }
        [HttpGet("id")]
        public async Task<ActionResult> GetById(int id)
        {
            try
            {
                var classData = await unitOfWork.Repository<ClassEntity>().GetByIdAsync(id);
                return Ok(classData);
            }
            catch(Exception)
            {
                throw;
            }
        }
        [HttpPost]
        public async Task<IActionResult> Create(ClassDto classDto, [FromServices] ILogService logService)
        {
            try
            {
                var entity = mapper.Map<ClassEntity>(classDto);
                await unitOfWork.Repository<ClassEntity>().AddAsync(entity);
                await unitOfWork.SaveAsync();
                await logService.LogInfoAsync($"Class created: {entity.ClassId}", nameof(ClassController));

                return Ok(entity);
            }
            catch (Exception ex)
            {
                await logService.LogErrorAsync(ex, HttpContext.Request.Path);
                return StatusCode(500, new { success = false, error = ex.Message });
            }
        }     
        [HttpPut("{id}")]
       public async Task<IActionResult> Update(int id,ClassDto classDto,[FromServices] ILogService logService)
        {
            try
            {
                var classEntity = await unitOfWork.Repository<ClassEntity>().GetByIdAsync(id);
                if (classEntity == null)
                {
                    await logService.LogInfoAsync($"Class with ID {id} not found", nameof(ClassController));

                    return NotFound(new
                    {
                        Success = false,
                        Message = "Class data not found"
                    });
                }

                classEntity.ClassName = classDto.ClassName;
                classEntity.Description = classDto.Description;

                unitOfWork.Repository<ClassEntity>().Update(classEntity);
                await unitOfWork.SaveAsync();

                return Ok(new
                {
                    Success = true,
                    Data = classEntity
                });
            }
            catch (Exception ex)
            {
                await logService.LogErrorAsync(ex, HttpContext.Request.Path);
                return StatusCode(500, new
                {
                    Success = false,
                    Message = "An error occurred while updating the class."
                });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id, [FromServices] ILogService logService)
        {
            try
            {
                var existing = await unitOfWork.Repository<ClassEntity>().GetByIdAsync(id);

                if (existing == null)
                {
                    await logService.LogInfoAsync($"Delete failed: Class with ID {id} not found", nameof(ClassController));
                    return NotFound(new
                    {
                        Success = false,
                        Message = "Class not found"
                    });
                }

                unitOfWork.Repository<ClassEntity>().Remove(existing);
                await unitOfWork.SaveAsync();

                await logService.LogInfoAsync($"Deleted Class: {existing.ClassName} (ID: {existing.ClassId})", nameof(ClassController));

                return Ok(new
                {
                    Success = true,
                    Message = "Data deleted successfully"
                });
            }
            catch (Exception ex)
            {
                await logService.LogErrorAsync(ex, HttpContext.Request.Path);
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }


    }
}
