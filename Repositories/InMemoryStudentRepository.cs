using System.Runtime.CompilerServices;
using PersonApi.Models;
using PersonApi.Models.Requests;
namespace PersonApi.Repositories;

public interface IStudentRepository
{
  public List<Student> GetStudents();
  public Student? GetStudentById(string id);
  public Student CreateStudent(Student studentToSave);
  public Student? UpdateStudent(string id, CreateStudentRequest req);
  public Student? DeleteStudent(string id);
}


public class InMemoryStudentRepository : IStudentRepository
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
    return students.FirstOrDefault(s => s.Id == id);
  }

  public Student CreateStudent(Student studentToSave)
  {
    students.Add(studentToSave);
    return studentToSave;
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