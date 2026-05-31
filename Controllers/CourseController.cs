using Microsoft.AspNetCore.Mvc;
using PersonApi.Models;
using PersonApi.Models.Requests;

namespace PersonApi.Controllers;

[ApiController]
[Route("[controller]")]

public class CoursesController : ControllerBase
{

  readonly List<Course> courses =
[
    new("API", "Learn how to create APIs"),
    new("Javascript", "Learn how to write javascript"),
    new("CSS", "Learn how to make beautiful pages"),
];

  [HttpGet]
  public ActionResult<List<Course>> GetCourses()

  {
    return Ok(courses);

  }

  [HttpGet]
  [Route("{id}")]

  public ActionResult<Course?> GetCourseById(string id)
  {
    try
    {
      Course? foundCourse = courses.FirstOrDefault(c => c.Id == id);
      if (foundCourse == null)
      {
        return NotFound("course not found");
      }

      return Ok(foundCourse);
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
      if (string.IsNullOrEmpty(request.Title) || string.IsNullOrEmpty(request.Description))
      {
        return BadRequest("fields required");
      }
      ;
      Course newCourse = new(request.Title, request.Description);
      courses.Add(newCourse);

      return Created("/courses", newCourse);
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
      Course? foundCourse = courses.FirstOrDefault(c => c.Id == id);
      if (foundCourse == null)
      {
        return NotFound("course not found ");
      }

      foundCourse.Title = request.Title;
      foundCourse.Description = request.Description;

      return Ok("foundCourse");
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
      Course? foundCourse = courses.FirstOrDefault(c => c.Id == id);
      if (foundCourse == null)
      {
        return NotFound("course not found");
      }

      return NoContent();
    }
    catch (Exception ex)
    {
      return BadRequest(ex);
    }
    ;
  }

}
