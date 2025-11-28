using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AngularApp3.Server.Models
{
    public class Class
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        public string Name { get; set; }
        public int TutorId { get; set; }
        public Teacher? Tutor { get; set; }
        public int ScheduleId { get; set; }
        public Schedule Schedule { get; set; }
        public List<Student> Students { get; set; }

    }
}
