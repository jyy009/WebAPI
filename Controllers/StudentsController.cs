
using Microsoft.AspNetCore.Mvc;
using PersonApi.Models;
using PersonApi.Models.Requests;
using PersonApi.Services;

namespace PersonApi.Controllers;

[ApiController]
[Route("[controller]")]



public class StudentsController(IStudentService studentService) : ControllerBase
// controllerbase contains all basic fxality for an endpoint so we can have functions and right status codes.
//so studentscontroller contains all functionalities from class controollerbase plus the ones i create aka 'legacy'. in the brackets you add any additional fxalities related to students 
{

  private readonly IStudentService _studentService = studentService;




  [HttpGet]
  public ActionResult<List<Student>> GetStudents()
  //'actionresult' is a way to make a call to our api and return a result on the call
  //can also add data type 'student'
  {
    return Ok(_studentService.GetStudents());
  }

  [HttpGet]
  [Route("{id}")] // /students/{id}
  public ActionResult<Student?> GetStudents(string id)
  {
    try
    {
      Student? found = _studentService.GetStudentById(id);

      if (found == null)
      {
        return NotFound("student not found");
      }

      return Ok(found);
    }
    catch (Exception ex)
    {
      return BadRequest(ex);
    }
  }

  [HttpPost]
  public ActionResult<Student> CreateStudent([FromBody] CreateStudentRequest req)
  {
    try
    {
      if (!ModelState.IsValid)
      {
        // return BadRequest(ModelState);
        return ValidationProblem(ModelState);
      }
      Student newStudent = _studentService.CreateStudent(req);

      return Created("/students", newStudent);
    }
    catch (Exception ex)
    {
      return BadRequest(ex);
    }
  }

  [HttpPut]
  [Route("{id}")]
  public ActionResult<Student?> UpdateStudent(string id, [FromBody] CreateStudentRequest req)

  {
    try
    {
      Student? updated = _studentService.UpdateStudent(id, req);

      return Ok(updated);
    }
    catch (Exception ex)
    {
      return BadRequest(ex);
    }
  }

  [HttpDelete]
  [Route("{id}")]
  public ActionResult<Student> DeleteStudent(string id)
  {
    try
    {
      Student? deleted = _studentService.DeleteStudent(id);
      return Ok(deleted);
    }
    catch (Exception ex)
    {
      return BadRequest(ex);
    }
    ;

  }
}


