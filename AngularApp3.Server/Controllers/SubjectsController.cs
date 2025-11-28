using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AngularApp3.Server.DTO;

namespace AngularApp3.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubjectsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SubjectsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("subjects")]
        public IActionResult Subjects()
        {
            return Ok(_context.Subjects.OrderBy(s => s.Name).ToList());
        }

        [HttpPost("subject")]
        public IActionResult Subject([FromBody] GetSubjectData data)
        {
            return Ok(_context.Subjects.Where(s => s.id == data.Id).Select(s=>new SubjectDTO { Id=s.id, Name=s.Name}).FirstOrDefault());
        }
    }

    public record GetSubjectData(int Id);
}
