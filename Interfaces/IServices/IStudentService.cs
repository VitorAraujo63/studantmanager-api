using StudentManager.DTO;
using StudentManager.Entities;

namespace StudentManager.Interfaces.IServices;

public interface IStudentService
{
    public List<Student> getStudents();
    public Student getStudentById(int id);
    public Student createStudent(studentDTO studentDTO);
    public Student updateStudent(int id, studentDTO studentDTO);
    public Student deleteStudent(int id);
}