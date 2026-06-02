using PersonApi.Models;
using PersonApi.Models.Requests;
using PersonApi.Repositories;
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

  private readonly IStudentRepository _repo;

  public StudentService(IStudentRepository repo)
  {
    _repo = repo;
  }

  public List<Student> GetStudents()
  {
    return _repo.GetStudents();
  }

  public Student? GetStudentById(string id)
  {
    return _repo.GetStudentById(id);
  }

  public Student CreateStudent(CreateStudentRequest req)
  {
    if (string.IsNullOrEmpty(req.Name) || string.IsNullOrEmpty(req.Email))
    {
      throw new ArgumentException("name and email required");
    }
    Student newStudent = new(req.Name, req.Email);

    _repo.CreateStudent(newStudent);
    return newStudent;
  }

  public Student? UpdateStudent(string id, CreateStudentRequest req)
  {
    Student? found = _repo.UpdateStudent(id, req);
    return found;
  }

  public Student? DeleteStudent(string id)
  {
    Student? deleted = _repo.DeleteStudent(id);
    
    return deleted;

  }
}
