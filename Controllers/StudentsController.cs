using Microsoft.AspNetCore.Mvc;
using StudentManager.DTO;
using StudentManager.Entities;
using StudentManager.Interfaces.IServices;

namespace StudentManager.Controllers;

[ApiController]
[Route("[controller]")]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _service;
    public StudentsController(IStudentService service)
    {
        _service = service;
    }

    [HttpGet("getStudents")]
    public IActionResult GetStudents()
    {
        try
        {
            return Ok(_service.getStudents());
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpGet("getStudentById/{id}")]
    public IActionResult GetStudentById(int id)
    {
        try
        {
            return Ok(_service.getStudentById(id));
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpPost("createStudent")]
    public IActionResult CreateStudent([FromBody] studentDTO student)
    {
        try
        {
            _service.createStudent(student);
            return Created("Student Created", student); 
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpPut("updateStudent/{id}")]
    public IActionResult UpdateStudent(int id, [FromBody] studentDTO student)
    {
        try
        {
            return  Ok(_service.updateStudent(id, student));
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpDelete("deleteStudent/{id}")]
    public IActionResult DeleteStudent(int id)
    {
        try
        {
            _service.deleteStudent(id);
            return NoContent();
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
}