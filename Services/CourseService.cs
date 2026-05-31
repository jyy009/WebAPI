using PersonApi.Models;
using PersonApi.Models.Requests;
namespace PersonApi.Services;

public interface ICourseService
{
  public List<Course> GetCourses();
  public Course? GetCourseById(string id);
  public Course CreateCourse(CreateCourseRequest request);

  public Course? UpdateCourse(string id, CreateCourseRequest request);

  public Course? DeleteCourse(string id);

}

public class CourseService: ICourseService
{
  private readonly List<Course> courses =
[
    new("API", "Learn how to create APIs"),
    new("Javascript", "Learn how to write javascript"),
    new("CSS", "Learn how to make beautiful pages"),
];

public List<Course> GetCourses()
  {
    return courses;
  }

public Course? GetCourseById(string id)
  {
    Course? foundCourse = courses.FirstOrDefault(c => c.Id == id);
    return foundCourse;
  }

public Course CreateCourse(CreateCourseRequest request)
  {
    if (string.IsNullOrEmpty(request.Title) || string.IsNullOrEmpty(request.Description))
    {
      throw new ArgumentException("fields required");
    };

    Course newCourse = new(request.Title, request.Description);
    courses.Add(newCourse);

    return newCourse;
  }

public Course? UpdateCourse (string id, CreateCourseRequest request)
  {
    Course? foundCourse = courses.FirstOrDefault(c => c.Id == id);
    if (foundCourse == null)
    {
      throw new ArgumentException("course not found");
    }

    foundCourse.Title = request.Title;
    foundCourse.Description = request.Description;

    return foundCourse;
  }

public Course? DeleteCourse (string id)
  {
    Course? foundCourse = courses.FirstOrDefault(c => c.Id == id);
    if (foundCourse == null)
    {
      return null;
    }

    courses.Remove(foundCourse);
    return foundCourse;
  }
}