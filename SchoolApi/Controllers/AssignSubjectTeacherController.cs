using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolApi.Infrastructure.Interfaces;

namespace SchoolApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssignSubjectTeacherController : ControllerBase
    {
        private readonly IMapper mapper;
        private readonly IUnitOfWork unitOfWork;
        private readonly ILogger<AssignSubjectTeacherController> logger;
        public AssignSubjectTeacherController(ILogger<AssignSubjectTeacherController> logger,IUnitOfWork unitOfWork,IMapper mapper)
        {
            this.logger = logger;   
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
            
        }

        [HttpGet]
        public  async Task<IActionResult> Get(string serch="",int page=1,int pageSize=10)
        {

            try
            {
                var result = await unitOfWork.GetAssignedSubjectTeacherDetailsAsync();

                if (result == null || !result.Any())
                    return NotFound("No data found.");
                if(string.IsNullOrEmpty(serch))
                {
                    var filterData = result.Select(x => new
                    {
                        x.SubjectName,
                        x.ClassName,
                        x.TeacherName,
                        x.CreatedDate
                    });
                   int count= filterData.Count();
                    var serchItem = serch.ToLower();
                   var filterData1= filterData.Where(x => x.TeacherName.ToLower().Contains(serchItem)|| x.SubjectName.ToLower().Contains(serchItem)|| x.ClassName.ToLower().Contains(serchItem)).ToList();
                    int totalPage = (int)Math.Ceiling((decimal)count / pageSize);
                    var finalAfterPagination = filterData1.Skip((page - 1) * pageSize).Take(pageSize).ToList();
                   

                    return Ok(finalAfterPagination);
                }
                else
                {
                    var lowerSerch = serch.ToLower();
                    var filterData2 = result.Where(x => x.ClassName.ToLower().Contains(lowerSerch) ||
                    x.SubjectName.ToLower().Contains(lowerSerch) || x.TeacherName.ToLower().Contains(lowerSerch));
              var finalData=filterData2.Select(x => new { x.SubjectName,x.ClassName,x.TeacherName,x.CreatedDate });
                    int count = lowerSerch.Count();
                    int totalPage = (int)Math.Ceiling((decimal)count /pageSize);
              var finalData1=filterData2.Select(x => new { x.SubjectName,x.ClassName,x.TeacherName,x.CreatedDate });
                    var finalAfterPagination= finalData.Skip((page-1) * pageSize).Take(pageSize).ToList();
                    return Ok(finalAfterPagination);
                }
            ;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error fetching assigned subject-teacher details.");
                return StatusCode(500, "An error occurred while fetching data.");
            }
        }
    }
}
