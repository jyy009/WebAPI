using Microsoft.AspNetCore.Mvc;
using PersonApi.Models;
using PersonApi.Models.Requests;
namespace PersonApi.Services;

[ApiController]
[Route("[controller]")]
public class CourseInstanceController(ICourseInstanceService service) : ControllerBase
{
  private readonly ICourseInstanceService _service = service;


  [HttpGet]
  public ActionResult<List<CourseInstance>> GetCourseInstance()
  {
    return Ok(_service.GetCourseInstances());
  }

  [HttpGet]
  [Route("{id}")]
  public ActionResult<List<CourseInstance>> GetCourseInstanceByStudentId(string id)
  {
    try
    {
      List<CourseInstance> found = _service.GetCourseInstanceByStudentId(id);
      return Ok(found);
    }
    catch (Exception ex)
    {
      return BadRequest(ex.Message);
    }
  }

  [HttpPost]
  public ActionResult<CourseInstance> CreateCourseInstance([FromBody] CreateCourseInstanceRequest request)
  {
    try
    {
      if (!ModelState.IsValid)
      {
        return ValidationProblem(ModelState);
      }
      CourseInstance created = _service.CreateCourseInstance(request);

      return Created("/courseinfo", created);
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

      // need to fix this endpoint
      CourseInstance? updated = _service.UpdateCourseInstance(id, request);
      return Ok(updated);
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
      CourseInstance? deleted = _service.DeleteCourseInstance(id);
      return Ok(deleted);
    }
    catch (Exception ex)
    {
      return BadRequest(ex);
    }
    ;

  }
}
