using PersonApi.Models;
using PersonApi.Models.Requests;
using PersonApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddSingleton<IStudentService, StudentService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();






// var grades = new List<Grade>
// {
//     new("A", courseInfos[0], students[0]),
//     new("B", courseInfos[0], students[1]),
//     new("C", courseInfos[1], students[2]),
//     new("D", courseInfos[1], students[0]),
// };



// courses //
// app.MapGet("/courses", () => Results.Ok(courses));

// app.MapGet("/courses/{id}", (string id) =>
// {
//     try
//     {
//         Course? foundCourse = courses.FirstOrDefault(c => c.Id == id);
//         if (foundCourse == null)
//         {
//             return Results.NotFound("course not found");
//         }

//         return Results.Ok(foundCourse);
//     }
//     catch
//     {
//         return Results.InternalServerError("error getting course");
//     }
//     ;

// });

// app.MapPost("/courses", (CreateCourseRequest request) =>
// {
//     try
//     {
//         if (string.IsNullOrEmpty(request.Title) || string.IsNullOrEmpty(request.Description))
//         {
//             return Results.BadRequest("fields required");
//         }
//         ;
//         Course newCourse = new(request.Title, request.Description);
//         courses.Add(newCourse);

//         return Results.Created("/courses", newCourse);
//     }
//     catch
//     {
//         return Results.BadRequest("could not post course");
//     }
//     ;
// });

// app.MapPut("/courses/{id}", (string id, CreateCourseRequest request) =>
// {
//     try
//     {
//         Course? foundCourse = courses.FirstOrDefault(c => c.Id == id);
//         if (foundCourse == null)
//         {
//             return Results.NotFound("course not found ");
//         }

//         foundCourse.Title = request.Title;
//         foundCourse.Description = request.Description;

//         return Results.Ok("foundCourse");
//     }
//     catch
//     {
//         return Results.InternalServerError("server error");
//     }
// });

// app.MapDelete("/courses/{id}", (string id) =>
// {
//     try
//     {
//         Course? foundCourse = courses.FirstOrDefault(c => c.Id == id);
//         if (foundCourse == null)
//         {
//             return Results.NotFound("course not found");
//         }

//         return Results.NoContent();
//     }
//     catch
//     {
//         return Results.InternalServerError("server error");
//     }
//     ;
// });

// course info //
// app.MapGet("/courseinfo", () => Results.Ok(courseInfos));

// app.MapGet("/courseinfo/{studentId}", (string studentId) =>
// {
//     var student = students.FirstOrDefault(s => s.Id == studentId);
//     if (student == null)
//     {
//         return Results.NotFound("student not found");
//     }

//     var studentCourses = courseInfos
//         .Where(ci => ci.Students.Any(s => s.Id == studentId))
//         .Select(ci => ci.Course)
//         .DistinctBy(c => c.Id)
//         .ToList();

//     return Results.Ok(studentCourses);
// });

// app.MapPost("/courseinfo/", (CreateCourseInfoRequest request) =>
// {
//     try
//     {
//         if (request.StartDate == default || request.EndDate == default || request.StartDate >= request.EndDate)
//         {
//             return Results.BadRequest("Valid StartDate and EndDate are required, with StartDate before EndDate");
//         }

//         if (request.Course == null)
//         {
//             return Results.BadRequest("Course is required");
//         }

//         if (request.Students?.Any() != true)
//         {
//             return Results.BadRequest("At least one student is required");
//         }

//         CourseInfo newCourseInfo = new(request.StartDate, request.EndDate, request.Course, request.Students);
//         courseInfos.Add(newCourseInfo);

//         return Results.Created("/courseinfo", newCourseInfo);
//     }
//     catch
//     {
//         return Results.InternalServerError("server error");
//     }
//     ;
// });

// app.MapPut("/courseinfo/{id}", (string id, CreateCourseInfoRequest request) =>
// {
//     try
//     {
//         if (string.IsNullOrWhiteSpace(id))
//         {
//             return Results.BadRequest("course info id is required");
//         }
//         if (request.StartDate == default || request.EndDate == default || request.StartDate >= request.EndDate)
//         {
//             return Results.BadRequest("Valid StartDate and EndDate are required, with StartDate before EndDate");
//         }
//         if (request.Course == null)
//         {
//             return Results.BadRequest("Course is required");
//         }

//         var existingCourseInfo = courseInfos.FirstOrDefault(ci => ci.Id == id);
//         if (existingCourseInfo is null)
//         {
//             return Results.NotFound("course info not found");
//         }


//         existingCourseInfo.StartDate = request.StartDate;
//         existingCourseInfo.EndDate = request.EndDate;
//         existingCourseInfo.Course = request.Course;
//         existingCourseInfo.Students = request.Students;

//         return Results.Ok(existingCourseInfo);
//     }
//     catch
//     {
//         return Results.InternalServerError("server error");
//     }
// });

// app.MapDelete("/courseinfo/{id}", (string id) =>
// {
//     try
//     {
//         CourseInfo? found = courseInfos.FirstOrDefault(s => s.Id == id);
//         if (found == null)
//         {
//             return Results.NotFound("course info not found");
//         }

//         courseInfos.Remove(found);
//         return Results.NoContent();

//     }
//     catch
//     {
//         return Results.InternalServerError("server error");
//     }

// });

// app.MapGet("/courseinfo/date-range", (DateTime startDate, DateTime endDate) =>
// {
//     if (startDate > endDate)
//     {
//         return Results.BadRequest("startDate must be on or before endDate");
//     }

//     var instancesBetweenDates = courseInfos
//         .Where(ci => ci.StartDate >= startDate && ci.EndDate <= endDate)
//         .ToList();

//     return Results.Ok(instancesBetweenDates);
// });





// app.MapGet("/students/{id}/courses", (string id) =>
// {
//     var student = students.FirstOrDefault(s => s.Id == id);
//     if (student is null)
//     {
//         return Results.NotFound();
//     }

//     var studentCourses = courseInfos
//         .Where(ci => ci.Students.Any(s => s.Id == id))
//         .Select(ci => ci.Course)
//         .DistinctBy(c => c.Id)
//         .ToList();

//     return Results.Ok(studentCourses);
// });


// app.MapGet("/grades", () => grades);

// app.MapPost("/grades", (CreateGradeRequest request) =>
// {
//     if (request is null)
//     {
//         return Results.BadRequest("Request body is required");
//     }

//     if (string.IsNullOrWhiteSpace(request.Value))
//     {
//         return Results.BadRequest("Grade value is required");
//     }

//     var gradeValue = request.Value.Trim().ToUpperInvariant();
//     var validGrades = new[] { "A", "B", "C", "D", "E", "F" };
//     if (!validGrades.Contains(gradeValue))
//     {
//         return Results.BadRequest("Grade must be A-F");
//     }

//     if (string.IsNullOrWhiteSpace(request.StudentId) || string.IsNullOrWhiteSpace(request.CourseId))
//     {
//         return Results.BadRequest("StudentId and CourseId are required");
//     }

//     var student = students.FirstOrDefault(s => s.Id == request.StudentId);
//     if (student is null)
//     {
//         return Results.NotFound("student not found");
//     }

//     var course = courses.FirstOrDefault(c => c.Id == request.CourseId);
//     if (course is null)
//     {
//         return Results.NotFound("course not found");
//     }

//     var courseInfo = courseInfos.FirstOrDefault(ci => ci.Course.Id == course.Id && ci.Students.Any(s => s.Id == student.Id));
//     if (courseInfo is null)
//     {
//         courseInfo = new CourseInfo(DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddMonths(1), course, new List<Student> { student });
//         courseInfos.Add(courseInfo);
//     }

//     var grade = new Grade(gradeValue, courseInfo, student);
//     grades.Add(grade);

//     return Results.Created($"/grades/{grade.Id}", grade);
// });

// app.MapGet("/students/{id}/grades", (string id) =>
// {
//     var student = students.FirstOrDefault(s => s.Id == id);
//     if (student is null)
//     {
//         return Results.NotFound();
//     }

//     var studentGrades = grades.Where(g => g.Student.Id == id)
//         .Select(g => new { GradeValue = g.Value, CourseName = g.CourseInfo.Course.Title })
//         .ToList();

//     return Results.Ok(studentGrades);
// });

// app.MapGet("/courses/{id}/grades", (string id) =>
// {
//     var course = courses.FirstOrDefault(c => c.Id == id);
//     if (course is null)
//     {
//         return Results.NotFound();
//     }

//     var courseGrades = grades.Where(g => g.CourseInfo.Course.Id == id)
//         .Select(g => new { GradeValue = g.Value, StudentName = g.Student.Name })
//         .ToList();

//     return Results.Ok(courseGrades);
// });

app.Run();

