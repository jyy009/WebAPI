namespace PersonApi.Models;

public class Grade(string value, CourseInfo courseInstance, Student student)
{
  public string Id { get; set; } = Guid.NewGuid().ToString();
  public string Value { get; set; } = value;
  public CourseInfo CourseInfo { get; set; } = courseInstance;
  public Student Student { get; set; } = student;
}