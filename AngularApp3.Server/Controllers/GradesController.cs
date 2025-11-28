using AngularApp3.Server.DTO;
using AngularApp3.Server.Models;
using AngularApp3.Server.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
namespace AngularApp3.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GradesController : ControllerBase
    {
        private readonly IGradeService _gradeService;

        public GradesController(IGradeService gradeService)
        {
            _gradeService = gradeService;
        }

        [HttpPost("grades")]
        public IActionResult Grades()
        {
            var login = User.FindFirst(ClaimTypes.Name)?.Value;
            var result = _gradeService.GetGradesForStudent(login);
            if (!result.Any()) return NotFound();

            return Ok(result);
        }

        [HttpPost("subjectGrades")]
        public IActionResult GradesForSubject([FromBody] GetSubjectGradesData data)
        {
            var login = User.FindFirst(ClaimTypes.Name)?.Value;
            var result = _gradeService.GetSubjectGradesForStudent(login, data.SubjectId);
            if (!result.Any()) return NotFound();
            return Ok(result);
        }

        [HttpGet("allSubjectGrades")]
        public IActionResult AllSubjectGrades()
        {
            var login = User.FindFirst(ClaimTypes.Name)?.Value;
            var result = _gradeService.GetAllSubjectGrades(login);
            if (!result.Any()) return NotFound();
            return Ok(result);
        }

        [HttpPost("AddGrade")]
        public IActionResult AddGrade([FromBody] AddGradeData data)
        {
            var newGrade = new Grade { Mark = data.Mark, Weight = data.Weight, SubjectId = data.SubjectId, Description = data.Description, StudentId = data.StudentId,Date=DateTime.UtcNow };
            _gradeService.AddGrade(newGrade);
            Console.WriteLine(newGrade.Mark);
            return Ok();
        }
        [HttpGet("GetGradesForClass/{SubjectDd}/{ClassId}")]
        public IActionResult GetGradesForClass(int SubjectDd, int ClassId )
        {
            return Ok(_gradeService.GetGradesForClass(SubjectDd, ClassId));
        }
    }
    public record AddGradeData(int Mark, int Weight, string Description, int SubjectId, int StudentId);
    public record GetSubjectGradesData(int SubjectId);
}
