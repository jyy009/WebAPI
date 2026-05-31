using Microsoft.AspNetCore.Mvc;
using PersonApi.Models;
using PersonApi.Models.Requests;

namespace PersonApi.Controllers;

[ApiController]
[Route("[controller]")]
public class CourseInstanceController : ControllerBase
{
  private readonly List<Course> courses =
    [
        new("API", "Learn how to create APIs"),
        new("Javascript", "Learn how to write javascript"),
        new("CSS", "Learn how to make beautiful pages"),
    ];

  private readonly List<Student> students =
    [
        new("ji", "test@gmail.com"),
        new("teds", "test@gmail.com"),
        new("aud", "test@gmail.com"),
    ];

  private readonly List<CourseInstance> courseInstance;

  public CourseInstanceController()
  {
    courseInstance =
        [
            new(
                new DateTime(2026, 5, 1),
                new DateTime(2026, 5, 30),
                courses[0],
                [students[0], students[1]]
            ),
            new(
                new DateTime(2026, 1, 1),
                new DateTime(2026, 1, 30),
                courses[1],
                [students[1], students[2]]
            ),
            new(
                new DateTime(2026, 3, 1),
                new DateTime(2026, 3, 30),
                courses[2],
                [students[0], students[2]]
            )
        ];
  }

  [HttpGet]
  public ActionResult<List<CourseInstance>> GetCourseInstance()
  {
    return Ok(courseInstance);
  }

  public ActionResult<CourseInstance?> GetCourseInstanceByStudentId(string id)
  {
    try
    {
      var student = students.FirstOrDefault(s => s.Id == id);
      if (student == null)
      {
        return NotFound("student not found");
      }

      var studentCourses = courseInstance
          .Where(ci => ci.Students.Any(s => s.Id == id))
          .Select(ci => ci.Course)
          .DistinctBy(c => c.Id)
          .ToList();

      return Ok(studentCourses);
    }
    catch (Exception ex)
    {
      return BadRequest(ex);
    }
  }

  [HttpPost]
  public ActionResult<CourseInstance> CreateCourseInstance([FromBody] CreateCourseInstanceRequest request)
  {
    try
    {
      CourseInstance newCourseInstance = new(request.StartDate, request.EndDate, request.Course, request.Students);
      courseInstance.Add(newCourseInstance);

      return Created("/courseinfo", newCourseInstance);
    }
    catch (Exception ex)
    {
      return BadRequest(ex);
    }
    ;
  }

  [HttpPut]
  [Route("{id}")]
  public ActionResult<CourseInstance> UpdateCourseInstance(string id, [FromBody] CreateCourseInstanceRequest request)
  {
    try
    {
      if (string.IsNullOrWhiteSpace(id))
      {
        return BadRequest("course info id is required");
      }
      if (request.StartDate == default || request.EndDate == default || request.StartDate >= request.EndDate)
      {
        return BadRequest("Valid StartDate and EndDate are required, with StartDate before EndDate ");
      }
      if (request.Course == null)
      {
        return BadRequest("Course is required");
      }

      CourseInstance? found = courseInstance.FirstOrDefault(ci => ci.Id == id);
      if (found is null)
      {
        throw new ArgumentException("course instance not found");
      }


      found.StartDate = request.StartDate;
      found.EndDate = request.EndDate;
      found.Course = request.Course;
      found.Students = request.Students;

      return Ok(found);
    }
    catch (Exception ex)
    {
      return BadRequest(ex);
    }
  }

  [HttpDelete]
  [Route("{id}")]
  public ActionResult<CourseInstance> DeleteCourseInstance(string id)
  {
    try
    {
      CourseInstance? found = courseInstance.FirstOrDefault(s => s.Id == id);
      if (found == null)
      {
        return NotFound("course info not found");
      }

      courseInstance.Remove(found);
      return Ok(courseInstance);
    }
    catch (Exception ex)
    {
      return BadRequest(ex);
    }
    ;

  }
}
