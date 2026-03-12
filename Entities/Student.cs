namespace StudentManager.Entities;

public class Student : EntityBase
{
    public string firstName { get; set; }
    public string lastName { get; set; }
    public string email { get; set; }
    public string course { get; set; }
}