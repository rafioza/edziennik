using AngularApp3.Server.DTO;
using AngularApp3.Server.Models;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AngularApp3.Server.Services
{
    public interface IGradeService
    {
        List<GradesDTO> GetGradesForStudent(string login);
        List<SubjectGradeDTO> GetSubjectGradesForStudent(string login, int subjectId);
        void AddGrade(Grade grade);
        List<SubjectGradesDTO> GetAllSubjectGrades(string login);
        List<ClassOfStudentsDTO> GetGradesForClass(int SubjectId, int ClassId);
    }

    public class GradeService : IGradeService
    {
        private readonly AppDbContext _context;

        public GradeService(AppDbContext context)
        {
            _context = context;
        }

        public List<GradesDTO> GetGradesForStudent(string login)
        {
            User user = _context.Users.Where(u => u.Login == login).FirstOrDefault();
            if (user == null) return new List<GradesDTO>();

            if (user.Type == 1)
            {
                Student student = _context.Students.Include(s => s.Grades).Where(s => s.UserId == user.Id).FirstOrDefault();
                if (student == null) return new List<GradesDTO>();

                return student.Grades
                .Select(g => new GradesDTO
                {
                    Id = g.Id,
                    Mark = g.Mark,
                    SubjectId = g.SubjectId,
                    Weight = g.Weight,
                    Description = g.Description,
                    Date = g.Date,
                })
                .ToList();
            }
            return new List<GradesDTO>();
        }

        public List<SubjectGradeDTO> GetSubjectGradesForStudent(string login, int subjectId)
        {
            User user = _context.Users.Where(u => u.Login == login).FirstOrDefault();
            if (user == null) return new List<SubjectGradeDTO>();

            if (user.Type == 1)
            {
                Student student = _context.Students.Include(s => s.Grades).Where(s => s.UserId == user.Id).FirstOrDefault();
                if (student == null) return new List<SubjectGradeDTO>();

                //_context.Grades.Include(g => g.Subject).Where(g => g.StudentId == userId).ToList();

                return student.Grades
            .Where(g => g.SubjectId == subjectId)
            //.OrderBy(g => g.Subject.Name)

            .Select(g => new SubjectGradeDTO
            {
                Id = g.Id,
                Mark = g.Mark,
                SubjectId = g.SubjectId,
                //Weight = g.Weight
            })
            //.OrderBy(g => g.)
            .ToList();
            }

            return new List<SubjectGradeDTO>();
        }

        public void AddGrade(Grade grade)
        {
            _context.Grades.Add(grade);
            _context.SaveChanges();
        }

        public List<SubjectGradesDTO> GetAllSubjectGrades(string login)
        {
            
            User user = _context.Users.Where(u => u.Login == login).FirstOrDefault();
            if (user == null) return new List<SubjectGradesDTO>();

            if (user.Type == 1)
            {
                Student student = _context.Students.Include(s => s.Grades).Where(s => s.UserId == user.Id).FirstOrDefault();
                if (student == null) return new List<SubjectGradesDTO>();

                return _context.Subjects.Include(s => s.Grades).Select(s => new SubjectGradesDTO
                {
                    SubjectId = s.id,
                    SubjectName = s.Name,
                    Grades = s.Grades.Where(g => g.StudentId == student.Id).Select(g => new GradesDTO
                    {
                        Id = g.Id,
                        Description = g.Description,
                        Mark = g.Mark,
                        Weight = g.Weight
                    }).ToList()
                }).OrderBy(sg => sg.SubjectName).ToList();
            }

            return new List<SubjectGradesDTO>();
        }
        public List<ClassOfStudentsDTO> GetGradesForClass(int SubjectId,int ClassId)
        {
            return _context.Classes.Include(c => c.Students).ThenInclude(s => s.Grades).Where(c => c.id == ClassId)
                .SelectMany(c => c.Students).Select(s => new ClassOfStudentsDTO
            {
                ClassId = s.ClassId,
                studentName = s.Name,
                studentSurname = s.Surname,
                Grades = s.Grades.Where(g => g.SubjectId == SubjectId).Select(g => new GradesDTO
                {
                    Id = g.Id,
                    Description = g.Description,
                    Mark = g.Mark,
                    Weight = g.Weight
                }).ToList()
            }).ToList();
        }
    }
}
