namespace PersonApi.Models.Requests;

public struct CreateCourseInstanceRequest
{
  public DateTime StartDate { get; set; } 
  public DateTime EndDate { get; set; } 
  public Course Course { get; set; } 
  public List<Student> Students { get; set; } 

}