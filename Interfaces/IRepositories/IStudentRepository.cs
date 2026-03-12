using StudentManager.DTO;
using StudentManager.Entities;

namespace StudentManager.Interfaces.IRepositories;

public interface IStudentRepository
{
    public List<Student> getStudents();
    public Student getStudentById(int id);
    public Student getStudentByEmail(string email);
    public Student createStudent(studentDTO studentDto);
    public Student updateStudent(int id, Student student);
    public Student deleteStudent(int id);
}