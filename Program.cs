using PersonApi.Models;
using PersonApi.Models.Requests;
using PersonApi.Repositories;
using PersonApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddSingleton<IStudentService, StudentService>();
builder.Services.AddSingleton<ICourseService, CourseService>();
builder.Services.AddSingleton<ICourseInstanceService, CourseInstanceService>();
builder.Services.AddSingleton<IStudentRepository, InMemoryStudentRepository>();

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

