using Microsoft.AspNetCore.Mvc;
using PersonApi.Models;
using PersonApi.Models.Requests;
using PersonApi.Services;

namespace PersonApi.Controllers;

[ApiController]
[Route("[controller]")]

public class CoursesController(ICourseService service) : ControllerBase
{

  private readonly ICourseService _service = service;

  [HttpGet]
  public ActionResult<List<Course>> GetCourses()

  {
    return Ok(_service.GetCourses());

  }

  [HttpGet]
  [Route("{id}")]
  public ActionResult<Course?> GetCourseById(string id)
  {
    try
    {

      Course? found = _service.GetCourseById(id);

      if (found == null)
      {
        return NotFound("course not found");
      }

      return Ok(found);
    }
    catch (Exception ex)
    {
      return BadRequest(ex);
    }
    ;
  }

  [HttpPost]
  public ActionResult<Course?> CreateCourse([FromBody] CreateCourseRequest request)
  {
    try
    {
      if (!ModelState.IsValid)
      {
        return ValidationProblem(ModelState);
      }
      Course created = _service.CreateCourse(request);

      return Created("/courses", created);
    }
    catch (Exception ex)
    {
      return BadRequest(ex);
    }
    ;
  }

  [HttpPut]
  [Route("{id}")]
  public ActionResult<Course?> UpdateCourse(string id, [FromBody] CreateCourseRequest request)

  {
    try
    {
      Course? updated = _service.UpdateCourse(id, request);
      return Created("/courses", updated);
    }
    catch (Exception ex)
    {
      return BadRequest(ex);
    }
    ;
  }

  [HttpDelete]
  [Route("{id}")]
  public ActionResult<Course?> DeleteCourse(string id)
  {
    try
    {
      Course? deleted = _service.DeleteCourse(id);

      return Ok(service.DeleteCourse(id));
    }
    catch (Exception ex)
    {
      return BadRequest(ex);
    }
    ;
  }
}
