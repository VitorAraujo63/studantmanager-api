using Microsoft.AspNetCore.Http.HttpResults;
using StudentManager.Data.Contexts;
using StudentManager.DTO;
using StudentManager.Entities;
using StudentManager.Interfaces.IRepositories;

namespace StudentManager.Repositories;

public class StudentRepository : IStudentRepository
{
    public readonly Context _database;

    public StudentRepository(Context database)
    {
        _database = database;
    }
    
    public List<Student> getStudents()
    {
        return _database.Students.ToList();
    }

    public Student getStudentById(int id)
    {
        Student student = _database.Students
            .Select(usr => usr)
            .Where(usr => usr.id == id)
            .First();
        
        return student;
    }

    public Student getStudentByEmail(string email)
    {
        Student studet = _database.Students
            .FirstOrDefault(usr => usr.email == email);
        
        return studet;
    }

    public Student createStudent(studentDTO student)
    {
        Student newStudent = new Student
        {
            firstName = student.firstName,
            lastName = student.lastName,
            email = student.email,
            course = student.course,
        };
            
        _database.Students.Add(newStudent);
        _database.SaveChanges();
        return newStudent;
    }

    public Student updateStudent(int id, Student student)
    {
        Student verifyStudent = getStudentById(id);
        
        if(verifyStudent == null) throw new Exception("Student not found!");
        
        verifyStudent.firstName = student.firstName;
        verifyStudent.lastName = student.lastName;
        verifyStudent.email = student.email;
        verifyStudent.course = student.course;
        
        _database.Students.Update(verifyStudent);
        _database.SaveChanges();
        
        return verifyStudent;
    }

    public Student deleteStudent(int id)
    {
        Student verifyStudent = getStudentById(id);

        if (verifyStudent == null) throw new Exception("Student not found!");

        _database.Students.Remove(verifyStudent);
        _database.SaveChanges();

        return verifyStudent;
    }
}