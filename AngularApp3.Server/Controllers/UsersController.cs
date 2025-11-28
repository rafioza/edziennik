using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AngularApp3.Server.DTO;
namespace AngularApp3.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsersController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet("GetUsers")]
        public IActionResult GetUsers()
        {
            return Ok(_context.Users.Select(u=> new UserDTO{Id=u.Id,Login=u.Login}));

        }
    }
}
