using System.ComponentModel.DataAnnotations;

namespace PersonApi.Models.Requests;

public struct CreateCourseRequest
{
  [Required(ErrorMessage = "Title is required")]
  [StringLength(100, MinimumLength = 3, ErrorMessage = "Title must be 3 to 100 characters")]
  public string Title { get; set; }
  [Required(ErrorMessage = "Description is required")]
  public string Description { get; set; }

}