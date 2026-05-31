using PersonApi.Models;
using PersonApi.Models.Requests;
namespace PersonApi.Services;

public interface IStudentService
{
  public List<Student> GetStudents();
  public Student? GetStudentById(string id);
  public Student CreateStudent(CreateStudentRequest req);
  public Student? UpdateStudent(string id, CreateStudentRequest req);
  public Student? DeleteStudent(string id);
}

public class StudentService : IStudentService
{
  private readonly List<Student> students =
 [
    new("ji", "test@gmail.com"),
    new("teds", "test@gmail.com"),
    new("aud", "test@gmail.com"),
  ];

  public List<Student> GetStudents()
  {
    return students;
  }

  public Student? GetStudentById(string id)
  {
    Student? found = students.FirstOrDefault(s => s.Id == id);
    return found;
  }

  public Student CreateStudent(CreateStudentRequest req)
  {
    if (string.IsNullOrEmpty(req.Name) || string.IsNullOrEmpty(req.Email))
    {
      throw new ArgumentException("name and email required");
    }

    Student newStudent = new(req.Name, req.Email);
    students.Add(newStudent);
    return newStudent;
  }

  public Student? UpdateStudent(string id, CreateStudentRequest req)
  {
    Student? found = students.FirstOrDefault(s => s.Id == id);
    if (found == null)
    {
      throw new ArgumentException("student not found");
    }

    found.Name = req.Name;
    found.Email = req.Email;

    return found;
  }

  public Student? DeleteStudent(string id)
  {
    Student? found = students.FirstOrDefault(s => s.Id == id);
    if (found == null)
    {
      return null;
    }

    students.Remove(found);
    return found;
  }

}