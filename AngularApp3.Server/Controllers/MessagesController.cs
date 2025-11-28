using AngularApp3.Server.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AngularApp3.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MessagesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MessagesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("GetMessages"), Authorize]
        public IActionResult GetMessages()
        {
            var user = User.FindFirst(ClaimTypes.Name)?.Value;
            var messages = _context.Messages
                .Include(m => m.Sender) 
                .Where(m => m.Recipient.Login == user)
                .Select(m => new
                {
                    id = m.Id,
                    Title = m.Title,
                    Sender = m.Sender.Login,
                    RecipientId = m.RecipientId,
                    Date = m.Date,
                    Read = m.Read
                })
                .ToList();

            return Ok(messages);


        }
        [HttpGet("GetMessage/{id}")]
        public IActionResult GetMessage(int id)
        {

            var message = _context.Messages
                .Include(m => m.Sender)
                .Where(m => m.Id == id)
                .Select(m => new
                {
                    id = m.Id,
                    Title = m.Title,
                    Content=m.Content,
                    Sender = m.Sender.Login,
                    RecipientId = m.RecipientId,
                    Date = m.Date,
                    Read = m.Read
                })
                .SingleOrDefault();

            return Ok(message);

        }
        [HttpPost("SendMessage")]
        public IActionResult SendMessage([FromBody]SendMessageData data)
        {
            var login = User.FindFirst(ClaimTypes.Name)?.Value;
            User user = _context.Users.FirstOrDefault(u => u.Login == login);
            if (user == null) return NotFound();
            var newMessage = new Message { Title = data.Title, Content = data.Content, SenderId = user.Id, RecipientId = data.RecipientId, Date = DateTime.UtcNow };
            _context.Messages.Add(newMessage);
            _context.SaveChanges();
            return Ok();
        }

        [HttpGet("GetUnreadMessages")]
        public IActionResult GetUnreadMessages()
        {
            var login = User.FindFirst(ClaimTypes.Name)?.Value;
            User user = _context.Users.FirstOrDefault(u => u.Login == login);
            if (user == null) return NotFound();
            return Ok(_context.Messages.Where(m => m.Recipient == user && !m.Read).Count());
        }

        [HttpGet("ReadMessage/{id}")]
        public IActionResult ReadMessage(int id)
        {
            Console.WriteLine($"wiadomość: {id}");
            var login = User.FindFirst(ClaimTypes.Name)?.Value;
            User user = _context.Users.FirstOrDefault(u => u.Login == login);
            if (user == null) return NotFound();
            Message msg = _context.Messages.Where(m=> m.Id == id).FirstOrDefault();
            if (msg == null) return NotFound();
            msg.Read = true;
            _context.SaveChanges();
            return Ok();
        }
    }
    public record SendMessageData(int RecipientId, string Title, string Content);
    
}
