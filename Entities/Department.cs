namespace ADO_NET_Lesson_04.Entities;

public class Department
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Financing { get; set; }
    public List<Teacher> Teachers { get; set; } = new List<Teacher>();
}
