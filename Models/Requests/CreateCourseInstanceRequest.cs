using System.ComponentModel.DataAnnotations;
using Microsoft.OpenApi;
using PersonApi.Validators;

namespace PersonApi.Models.Requests;

public struct CreateCourseInstanceRequest
{
  [Required(ErrorMessage = "Start date required")]
  [PresentDateValidation()]
  public DateTime StartDate { get; set; }

  [DateGreaterThanValidation(nameof(StartDate), ErrorMessage = "End date must be later than start date")]
  [Required(ErrorMessage = "End date required")]
  public DateTime EndDate { get; set; }

  [Required(ErrorMessage = "Course required")]
  public string CourseId { get; set; }

  [Required(ErrorMessage = "Students required")]
  public List<Student> Students { get; set; }

}