namespace AngularApp3.Server.DTO
{
    public class AttendanceForDate
    {
        public DateTime Date { get; set; }
        public List<AttendanceDTO> Attendances { get; set; }
        public int ExcusedCount { get; set; }
        public int AbsentCount { get; set; }
        public int LateCount { get; set; }
        public int ExemptCount { get; set; }
    }
}
