using AngularApp3.Server.Models;

namespace AngularApp3.Server.DTO
{
    public class ScheduleDTO
    {
        public int Id { get; set; }
        public int ClassId  { get; set; }

        public string ClassName { get; set; }

        public List<LessonDTO> Lessons { get; set; }
    }

    public class LessonDTO
    {
        public int Id { get; set; }
        public string Start { get; set; }   
        public string End { get; set; }
        public string SubjectName { get; set; }  
        public string TeacherFirstName { get; set; }
        public string TeacherLastName { get; set; } 
        public string Classroom { get; set; }
        public int DayOfWeek { get; set; }
    }
}
