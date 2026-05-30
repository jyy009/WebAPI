using Microsoft.AspNetCore.Mvc;
using PersonApi.Models;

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
}
