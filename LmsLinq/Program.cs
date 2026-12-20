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
record InactiveStudent(string StudentNumber, string FullName, DateTime? LastLogin);
