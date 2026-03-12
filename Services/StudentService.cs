using StudentManager.DTO;
using StudentManager.Entities;
using StudentManager.Interfaces.IRepositories;
using StudentManager.Interfaces.IServices;

namespace StudentManager.Services;

public class StudentService : IStudentService
{
    public readonly IStudentRepository _repository;
    public StudentService(IStudentRepository repository)
    {
        _repository = repository;
    }


    public List<Student> getStudents()
    {
        return _repository.getStudents();
    }

    public Student getStudentById(int id)
    {
        return _repository.getStudentById(id);
    }

    public Student createStudent(studentDTO studentDto)
    {
        if(studentDto.firstName == null || studentDto.firstName == "") throw new Exception("First name cannot be empty");
        
        if(studentDto.firstName.Length > 50) throw new Exception("First name is too long");

        if (studentDto == null) throw new Exception("The students data cannot be empty or null");

        if (studentDto.email.Contains("@faculdade.edu"))
        {
            var verifyEmail = _repository.getStudentByEmail(studentDto.email);
            if (verifyEmail == null)
            {
                return _repository.createStudent(studentDto);

            }
            else
            {
                throw new Exception("Email is already exist");
            }
        }
        else
        {
            throw new Exception("The email is invalid");
        }


    }

    public Student updateStudent(int id, studentDTO studentDto)
    {
        Student verifyStudent = _repository.getStudentById(id);
        
        if (verifyStudent == null) throw new Exception("Student not exist");
        
        verifyStudent.firstName = studentDto.firstName;
        verifyStudent.lastName = studentDto.lastName;
        verifyStudent.email = studentDto.email;
        verifyStudent.course = studentDto.course;
        
        return _repository.updateStudent(verifyStudent.id, verifyStudent);
    }

    public Student deleteStudent(int id)
    {
        Student verifyStudent = _repository.deleteStudent(id);
        if (verifyStudent == null) throw new Exception("Student not exist");
        
        return _repository.deleteStudent(id);
    }
}