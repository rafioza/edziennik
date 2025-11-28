using AngularApp3.Server.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AngularApp3.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StudentsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("students")]
        public IActionResult GetStudents()
        {
            return Ok(_context.Students.Include(s => s.Class).Include(s => s.User).Select(s => new StudentDTO
            {
                Id = s.Id,
                Name = s.Name,
                Surname = s.Surname,
                ClassName = s.Class.Name,
                UserLogin = s.User.Login
            }).ToList()
            );
        }
        [HttpGet("GetStudentsOfClass/{classid}")]
        public IActionResult GetStudentsOfClass(int classid)
        {
            return Ok(_context.Students.Include(s => s.Class).Include(s => s.User).Where(s=>s.ClassId==classid).Select(s => new StudentDTO
            {
                Id = s.Id,
                Name = s.Name,
                Surname = s.Surname,
                ClassName = s.Class.Name,
                UserLogin = s.User.Login
            }).ToList()
            );
        }
    }
}
