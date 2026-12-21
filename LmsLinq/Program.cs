using LmsLinq;
using LmsLinq.Data;
using LmsLinq.Models;

// Pure C# (.NET 10) in-memory LMS — practice LINQ against real-shaped data.
var db = LmsDb.CreateSeeded(seed: 42);

// Q01
Console.WriteLine("=== Q1 ===");
var today = new DateTime(2026, 3, 15);
var cutoffDate = today.AddDays(-30);

var q01Query =
    from studentProfile in db.StudentList
    where studentProfile.AdmissionDate.Year == 2025
          && (studentProfile.User.LastLoginAtUtc == null || studentProfile.User.LastLoginAtUtc <= cutoffDate)
    orderby studentProfile.User.LastLoginAtUtc ascending, studentProfile.StudentNumber ascending
    select new InactiveStudent
    (
        StudentNumber: studentProfile.StudentNumber,
        FullName: $"{studentProfile.User.FirstName} {studentProfile.User.LastName}",
        LastLogin: studentProfile.User.LastLoginAtUtc
    );

var q01Method = db
    .StudentList
    .Where(studentProfile => studentProfile.AdmissionDate.Year == 2025 && (studentProfile.User.LastLoginAtUtc == null || studentProfile.User.LastLoginAtUtc <= cutoffDate))
    .OrderBy(studentProfile => studentProfile.User.LastLoginAtUtc)
    .ThenBy(studentProfile => studentProfile.StudentNumber)
    .Select(studentProfile => new InactiveStudent(
        StudentNumber: studentProfile.StudentNumber,
        FullName: $"{studentProfile.User.FirstName} {studentProfile.User.LastName}",
        LastLogin: studentProfile.User.LastLoginAtUtc
    ));

foreach (var student in q01Query)
{
    Console.WriteLine($"{student.StudentNumber} {student.FullName} last login: {student.LastLogin?.ToString("yyyy-MM-dd") ?? "never"}");
}

Console.WriteLine();

foreach (var student in q01Method)
{
    Console.WriteLine($"{student.StudentNumber} {student.FullName} last login: {student.LastLogin?.ToString("yyyy-MM-dd") ?? "never"}");

}

// Q02
Console.WriteLine("=== Q2 ===");

var q02Query =
    (
        from lesson in db.LessonList
        where lesson.Module.Course.Code == "CS101" && lesson.Module.SortOrder == 1
        orderby lesson.SortOrder
        select new FirstModuleLesson(
            SortOrder: lesson.SortOrder,
            Title: lesson.Title,
            EstimatedMinutes: lesson.EstimatedMinutes ?? 0
        )
    ).ToList();

var q02Method = db.LessonList
    .Where(lesson => lesson.Module.Course.Code == "CS101" && lesson.Module.SortOrder == 1)
    .OrderBy(lesson => lesson.SortOrder)
    .Select(lesson => new FirstModuleLesson(
            SortOrder: lesson.SortOrder,
            Title: lesson.Title,
            EstimatedMinutes: lesson.EstimatedMinutes ?? 0
    )).ToList();

var queryTotalModuleTime = q02Query.Sum(lesson => lesson.EstimatedMinutes);
var methodTotalModuleTime = q02Method.Sum(lesson => lesson.EstimatedMinutes);

foreach (var lesson in q02Query)
{
    Console.WriteLine($"{lesson.SortOrder}. {lesson.Title} ({lesson.EstimatedMinutes} min)");
}

Console.WriteLine($"Total Module Time: {queryTotalModuleTime} min");

Console.WriteLine();

foreach (var lesson in q02Method)
{
    Console.WriteLine($"{lesson.SortOrder}. {lesson.Title} ({lesson.EstimatedMinutes} min)");
}

Console.WriteLine($"Total Module Time: {methodTotalModuleTime} min");

// Q03
Console.WriteLine("=== Q3 ===");

var q03Sections = db.SectionList
    .Where(section => section.Term.TermCode == "2026-SPRING" && section.Enrollments.Count == 0)
    .OrderBy(section => section.SectionCode)
    .Select(section => new ZeroStudentSection(
        SectionCode: section.SectionCode,
        CourseTitle: section.Course.Title,
        Capacity: section.Capacity
    ));

foreach (var section in q03Sections)
{
    Console.WriteLine($"{section.SectionCode} {section.CourseTitle} (capacity {section.Capacity})");
}

// Q04
Console.WriteLine("=== Q4 ===");

var q04SeniorInstructors = db.InstructorList
    .Where(instructor => instructor.Department.Code == "SE")
    .OrderBy(instructor => instructor.HireDate)
    .ThenBy(instructor => instructor.EmployeeNumber)
    .Take(5)
    .Select(instructor => new SeniorInstructor(
        HireDate: instructor.HireDate,
        FullName: $"{instructor.User.FirstName} {instructor.User.LastName}",
        Title: instructor.AcademicTitle ?? "TBD"
    ));

foreach (var instructor in q04SeniorInstructors)
{
    Console.WriteLine($"{instructor.HireDate:yyyy-MM-dd} {instructor.FullName}, {instructor.Title}");
}

record InactiveStudent(string StudentNumber, string FullName, DateTime? LastLogin);
record FirstModuleLesson(short SortOrder, string Title, int EstimatedMinutes);
record ZeroStudentSection(string SectionCode, string CourseTitle, short Capacity);
record SeniorInstructor(DateOnly HireDate, string FullName, string Title);