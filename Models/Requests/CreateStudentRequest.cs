using System.ComponentModel.DataAnnotations;

namespace PersonApi.Models.Requests;

public struct CreateStudentRequest
{
  [Required(ErrorMessage = "Name required")]
  public string Name { get; set; }
  [Required(ErrorMessage = "Email required")]
  [RegularExpression(@"^[^\s@]+@[^\s@]+\.[^\s@]+$", ErrorMessage = "Email is invalid format")]
  public string Email { get; set; }
}