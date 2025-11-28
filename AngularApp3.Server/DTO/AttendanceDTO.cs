namespace AngularApp3.Server.DTO
{
    public class AttendanceDTO
    {
        public int Id { get; set; }
        public AttendanceType Type { get; set; }
        public string Student { get; set; }
        public string Subject { get; set; }
        public DateTime date { get; set; }
    }
}
