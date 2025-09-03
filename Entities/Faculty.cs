namespace ADO_NET_Lesson_04.Entities;

public class Faculty
{
    public int FacultyId { get; set; }
    public string FacultyName { get; set; }
    public List<Student> Students { get; set; } = new List<Student>();


}
