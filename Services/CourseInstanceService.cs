using Microsoft.AspNetCore.Mvc;
using PersonApi.Models;
using PersonApi.Models.Requests;

public interface ICourseInstanceService
{
  public List<CourseInstance> GetCourseInstances();
  public List<CourseInstance> GetCourseInstanceByStudentId(string id);
  public CourseInstance CreateCourseInstance(CreateCourseInstanceRequest req);
  public CourseInstance? UpdateCourseInstance(string id, CreateCourseInstanceRequest req);
  public CourseInstance? DeleteCourseInstance(string id);

}
public class CourseInstanceService : ICourseInstanceService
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

  public CourseInstanceService()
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
  private Course? GetCourseById(string id) =>
        courses.FirstOrDefault(c => c.Id == id);

  public List<CourseInstance> GetCourseInstances()
  {
    return courseInstance;
  }

  public List<CourseInstance> GetCourseInstanceByStudentId(string id)
  {
    List<CourseInstance> found = courseInstance
        .Where(ci => ci.Students.Any(s => s.Id == id))
        .ToList();
    return found;
  }

  public CourseInstance CreateCourseInstance(CreateCourseInstanceRequest request)
  {
    // CourseInstance newCourseInstance = new(request.StartDate, request.EndDate, request.CourseId, request.Students);
    // courseInstance.Add(newCourseInstance);
    // return newCourseInstance;
    Course? course = GetCourseById(request.CourseId);
    if (course == null)
      throw new KeyNotFoundException("Course not found");


    var newCourseInstance = new CourseInstance(
        request.StartDate,
        request.EndDate,
course,
        request.Students);

    courseInstance.Add(newCourseInstance);
    return newCourseInstance;

  }

  public CourseInstance? UpdateCourseInstance(string id, CreateCourseInstanceRequest request)
  {
    CourseInstance? found = courseInstance.FirstOrDefault(ci => ci.Id == id);
    if (found is null)
    {
      throw new ArgumentException("course instance not found");
    }

    var course = GetCourseById(request.CourseId);
    if (course == null)
      throw new KeyNotFoundException("Course not found");

    found.StartDate = request.StartDate;
    found.EndDate = request.EndDate;
    found.Course = course;
    found.Students = request.Students;

    return found;
  }

  public CourseInstance? DeleteCourseInstance(string id)
  {
    CourseInstance? found = courseInstance.FirstOrDefault(s => s.Id == id);
    if (found == null)
    {
      throw new ArgumentException("course instance not found");
    }

    courseInstance.Remove(found);
    return found;
  }


}