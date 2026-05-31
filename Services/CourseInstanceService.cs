// using PersonApi.Models;

// public interface ICourseInstanceService
// {
//   public List<CourseInstance> GetCourseInstances();
// }
// public class CourseInstanceService
// {
//   private readonly List<Course> courses =
//     [
//         new("API", "Learn how to create APIs"),
//         new("Javascript", "Learn how to write javascript"),
//         new("CSS", "Learn how to make beautiful pages"),
//     ];

//   private readonly List<Student> students =
//     [
//         new("ji", "test@gmail.com"),
//         new("teds", "test@gmail.com"),
//         new("aud", "test@gmail.com"),
//     ];

//   private readonly List<CourseInstance> courseInstance;

//   public CourseInstanceController()
//   {
//     courseInstance =
//         [
//             new(
//                 new DateTime(2026, 5, 1),
//                 new DateTime(2026, 5, 30),
//                 courses[0],
//                 [students[0], students[1]]
//             ),
//             new(
//                 new DateTime(2026, 1, 1),
//                 new DateTime(2026, 1, 30),
//                 courses[1],
//                 [students[1], students[2]]
//             ),
//             new(
//                 new DateTime(2026, 3, 1),
//                 new DateTime(2026, 3, 30),
//                 courses[2],
//                 [students[0], students[2]]
//             )
//         ];
// }
//   public List<CourseInstance> GetCourseInstances()
//   {
//     return courseInstance;
//   }

// }