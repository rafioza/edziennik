using AngularApp3.Server.DTO;
using AngularApp3.Server.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AngularApp3.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClassController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ClassController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet("GetClasses")]
        public IActionResult GetClasses()
        {
            var result = _context.Classes.Select(c => new ClassDTO
            {
                Id= c.id,
                Name= c.Name,
            }).ToList();

            return Ok(result);
        }
        //[HttpPost("GetClass/{id}")]
        //public IActionResult GetClass(int id)
        //{
        //    var result = _context.Classes.Where(c=>c.id==id).Select(c => new ClassDTO
        //    {
        //        Id = c.id,
        //        Name = c.Name,
        //    });

        //    return Ok(result);
        //}
    }
}
