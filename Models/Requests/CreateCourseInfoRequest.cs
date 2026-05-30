namespace PersonApi.Models.Requests;

public struct CreateCourseInfoRequest
{
  public DateTime StartDate { get; set; } 
  public DateTime EndDate { get; set; } 
  public Course Course { get; set; } 
  public List<Student> Students { get; set; } 

}