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
    public class StudentsController : ControllerBase
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly ILogger<StudentsController> _logger;
        public StudentsController(IUnitOfWork uow, IMapper mapper, ILogger<StudentsController> logger)
        {
            _uow = uow;
            _mapper = mapper;
            _logger = logger;
        }
        [HttpGet]
        public  async Task<ActionResult> GetAll()
        {
             var students=await _uow.Repository<StudentEntity>().GetAllAsync();
            //var result = _mapper.Map<IEnumerable<StudentDto>>(students);
            return Ok(students);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var entity = await _uow.Repository<StudentEntity>().GetByIdAsync(id);
            if (entity == null) return NotFound();
            return Ok(entity);
        }
        [HttpPost]
        public async Task<IActionResult> Create(StudentDto dto)
        {
            var entity = _mapper.Map<StudentEntity>(dto);
            await _uow.Repository<StudentEntity>().AddAsync(entity);
            await _uow.SaveAsync();
            _logger.LogInformation("Added student: {Name}", entity.Name);
            return Ok(_mapper.Map<StudentDto>(entity));
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, StudentDto dto)
        {
            var repo = _uow.Repository<StudentEntity>();
            var existing = await repo.GetByIdAsync(id);
            if (existing == null) return NotFound();
            existing.Name = dto.Name;
            existing.RollNo = dto.RollNo;
            existing.Gender = dto.Gender;
            existing.Dob = dto.Dob;
            existing.Address = dto.Address;
            existing.ClassId = dto.ClassId;
            repo.Update(existing);
            await _uow.SaveAsync();
            return Ok(existing);
        
       /*     return Ok(_mapper.Map<StudentDto>(existing))*/;
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var repo = _uow.Repository<StudentEntity>();
            var existing = await repo.GetByIdAsync(id);
            if (existing == null) return NotFound();

            repo.Remove(existing);
            await _uow.SaveAsync();
            return Ok("Deleted successfully");
        }

    }
}
