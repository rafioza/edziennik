namespace AngularApp3.Server.DTO
{
    public class SubjectGradesDTO
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public List<GradesDTO> Grades { get; set; } = new List<GradesDTO>();
    }
}
