namespace PersonApi.Models.Requests;

public struct CreateGradeRequest
{
  public string Value { get; set; }
  public CourseInstance CourseInfo { get; set; }
  public List<Student> Students { get; set; }
}