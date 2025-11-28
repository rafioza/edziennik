namespace AngularApp3.Server.DTO
{
    public class GradesDTO
    {
        public int Id { get; set; }
        public int Mark { get; set; }
        public int SubjectId { get; set; }
        public int Weight { get; set; }
        public string Description { get; set; }
        public DateTime Date { get; set; }
    }
}
