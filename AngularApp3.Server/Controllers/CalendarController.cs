using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AngularApp3.Server.DTO;
using System.Security.Claims;
using System.Runtime.Intrinsics.Arm;

namespace AngularApp3.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CalendarController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CalendarController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("getEvents")]
        public IActionResult GetEvents()
        {
            return Ok(_context.Events.ToList());
        }

        [HttpGet("getSchedule")]
        public IActionResult GetSchedule()
        {
            var login = User.FindFirst(ClaimTypes.Name)?.Value;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;

            if (role == "Teacher")
            {
                var schedules = _context.Schedules
                    .Include(s => s.Lessons)
                     .ThenInclude(l => l.Subject)
                 .Include(s => s.Lessons)
                     .ThenInclude(l => l.Teacher)
                 .Include(s => s.Class)
                 .Where(s => s.Lessons.Any(l => l.Subject.Teacher.User.Login == login))
                 .Select(s => new ScheduleDTO
                 {
                     Id = s.Id,
                     ClassId = s.ClassId,
                     ClassName = s.Class.Name,
                     Lessons = s.Lessons.Where(l => l.Subject.Teacher.User.Login == login).Select(l => new LessonDTO
                     {
                         Id = l.Id,
                         Start = l.Start.ToString(@"hh\:mm"),
                         End = l.End.ToString(@"hh\:mm"),
                         SubjectName = l.Subject.Name,
                         TeacherFirstName = l.Teacher.Name,
                         TeacherLastName = l.Teacher.Surname,
                         Classroom = l.Classroom,
                         DayOfWeek = (int)l.DayOfWeek,
                     }).ToList()
                 }).ToList();

                return Ok(schedules);
            }
            else if (role == "Student")
            {
                var schedules = _context.Schedules
                 .Include(s => s.Lessons)
                     .ThenInclude(l => l.Subject)
                 .Include(s => s.Lessons)
                     .ThenInclude(l => l.Teacher)
                 .Include(s => s.Class)
                 .Where(s => s.Class.Students.Any(s2 => s2.User.Login == login))
                 .Select(s => new ScheduleDTO
                 {
                     Id = s.Id,
                     ClassId = s.ClassId,
                     ClassName = s.Class.Name,
                     Lessons = s.Lessons.Select(l => new LessonDTO
                     {
                         Id = l.Id,
                         Start = l.Start.ToString(@"hh\:mm"),
                         End = l.End.ToString(@"hh\:mm"),
                         SubjectName = l.Subject.Name,
                         TeacherFirstName = l.Teacher.Name,
                         TeacherLastName = l.Teacher.Surname,
                         Classroom = l.Classroom,
                         DayOfWeek = (int)l.DayOfWeek,
                     }).ToList()
                 }).ToList();

                return Ok(schedules);
            }

            return BadRequest();
        }
    }
}
