using AngularApp3.Server.DTO;
using AngularApp3.Server.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace AngularApp3.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AttendanceController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("GetAttendance"), Authorize]
        public IActionResult GetAttendance()
        {
            var login = User.FindFirst(ClaimTypes.Name)?.Value;
            var user = _context.Users.Where(u => u.Login == login).FirstOrDefault();
            if (user == null) return NotFound();

            var attendance = _context.Attendances
                .Where(a => a.Student.UserId == user.Id)
                .Select(a => new AttendanceDTO
                {
                    Id = a.Id,
                    Type = a.Type,
                    Subject = a.Subject.Name,
                    Student = a.Student.Name+" "+a.Student.Surname,
                    date = a.Date.ToUniversalTime(),
                }).OrderBy(a=>a.date).ToList();

            return Ok(attendance);
        }

        [HttpGet("GetAttendance/{id}"), Authorize]
        public IActionResult GetAttendanceById(int id)
        {
            var login = User.FindFirst(ClaimTypes.Name)?.Value;
            var user = _context.Users.Where(u => u.Login == login).FirstOrDefault();
            if (user == null) return NotFound();

            var attendance = _context.Attendances
                .Where(a => a.Id == id)
                .Select(a => new AttendanceDTO
                {
                    Id = a.Id,
                    Type = a.Type,
                    Subject = a.Subject.Name,
                    Student = a.Student.Name + " " + a.Student.Surname,
                    date = a.Date.ToUniversalTime(),
                }).FirstOrDefault();

            return Ok(attendance);
        }

        [HttpPost("AddAttendance")]
        public IActionResult AddAttendance([FromBody] List<AddAttendanceData> data)
        {
            var list = new List<Attendance>();

            foreach (var a in data)
            {
                list.Add(new Attendance
                {
                    Date = a.Date,
                    SubjectId = a.SubjectId,
                    StudentId = a.StudentId,
                    Type = a.Type
                });
            }

            _context.Attendances.AddRange(list);
            _context.SaveChanges();

            return Ok();
        }

        [HttpGet("GetAttendanceForDates")]
        public IActionResult GetAllSubjectGrades()
        {
            var login = User.FindFirst(ClaimTypes.Name)?.Value;
            User user = _context.Users.Where(u => u.Login == login).FirstOrDefault();
            if (user == null) return BadRequest();

            if (user.Type == 1)
            {
                Student student = _context.Students.Include(s => s.Grades).Where(s => s.UserId == user.Id).FirstOrDefault();
                if (student == null) return BadRequest();

                var attendances = _context.Attendances
                                    .Include(a => a.Student)
                                    .Include(a => a.Subject)
                                    .ToList();

                var grouped = attendances.Where(a=>a.Student==student)
                    .GroupBy(a => a.Date.Date)
                    .Select(g => new AttendanceForDate
                    {
                        Date = g.Key,
                        ExcusedCount = g.Count(a => a.Type == AttendanceType.Excused),
                        AbsentCount = g.Count(a => a.Type == AttendanceType.Absent),
                        LateCount = g.Count(a => a.Type == AttendanceType.Late),
                        ExemptCount = g.Count(a => a.Type == AttendanceType.Exempt),
                        Attendances = g.Select(a => new AttendanceDTO
                        {
                            Id = a.Id,
                            Type = a.Type,
                            date = a.Date,
                            Student = a.Student.Name + " " + a.Student.Surname,
                            Subject = a.Subject.Name
                        }).ToList()
                    })
                    .ToList();

                return Ok(grouped);
            }

            return BadRequest();
        }

        [HttpGet("GetAttendanceForStudent/{studentid}")]
        public IActionResult GetAttendanceForStudent(int studentid)
        {
            
                Student student = _context.Students.Include(s => s.Grades).Where(s => s.Id == studentid).FirstOrDefault();
                if (student == null) return BadRequest();

                var attendances = _context.Attendances
                                    .Include(a => a.Student)
                                    .Include(a => a.Subject)
                                    .ToList();

                var grouped = attendances.Where(a => a.Student == student)
                    .GroupBy(a => a.Date.Date)
                    .Select(g => new AttendanceForDate
                    {
                        Date = g.Key,
                        ExcusedCount = g.Count(a => a.Type == AttendanceType.Excused),
                        AbsentCount = g.Count(a => a.Type == AttendanceType.Absent),
                        LateCount = g.Count(a => a.Type == AttendanceType.Late),
                        ExemptCount = g.Count(a => a.Type == AttendanceType.Exempt),
                        Attendances = g.Select(a => new AttendanceDTO
                        {
                            Id = a.Id,
                            Type = a.Type,
                            date = a.Date,
                            Student = a.Student.Name + " " + a.Student.Surname,
                            Subject = a.Subject.Name
                        }).ToList()
                    })
                    .ToList();

                return Ok(grouped);
            

            
        }
    }

    public record AddAttendanceData(int StudentId, int SubjectId, AttendanceType Type, DateTime Date);
}
