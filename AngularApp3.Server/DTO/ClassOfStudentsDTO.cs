namespace AngularApp3.Server.DTO
{
    public class ClassOfStudentsDTO
    {
        public int ClassId {  get; set; }
        public string studentName { get; set; }
        public string studentSurname { get; set; }
        public  List<GradesDTO> Grades { get; set; }
    }
}
