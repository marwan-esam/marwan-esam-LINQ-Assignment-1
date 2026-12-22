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

// Q05
Console.WriteLine("=== Q5 ===");

var dayOrder = "SMTWRF";
var q05StudentClasses = db.StudentList
    .Where(student => student.StudentNumber == "S202500108")
    .SelectMany(student => student.Enrollments)
    .Where(enrollment => enrollment.Section.Term.TermCode == "2026-SPRING" && enrollment.EnrollmentStatus.Code == "ENROLLED")
    .SelectMany(enrollment => enrollment.Section.MeetingSlots)
    .OrderBy(slot => dayOrder.IndexOf(char.ToUpperInvariant(slot.DayCode)))
    .ThenBy(slot => slot.StartTime)
    .Select(slot => new StudentEnrolledClass(
        DayCode: slot.DayCode,
        StartTime: slot.StartTime,
        EndTime: slot.EndTime,
        CourseCode: slot.Section.Course.Code,
        CourseTitle: slot.Section.Course.Title,
        Room: slot.Section.Location ?? "TBD"
    ));

foreach (var studentClass in q05StudentClasses)
{
    Console.WriteLine($"{studentClass.DayCode} {studentClass.StartTime:HH:mm}-{studentClass.EndTime:HH:mm} {studentClass.CourseCode} {studentClass.CourseTitle} @ {studentClass.Room}");
}

// Q06
Console.WriteLine("=== Q6 ===");

var q06Sections = db.InstructorList
    .Where(instructor => instructor.EmployeeNumber == "EMP-2015-1000")
    .SelectMany(instructor => instructor.SectionAssignments)
    .Where(instructor => instructor.Section.Term.TermCode == "2026-SPRING")
    .Select(instructor => new
    {
        instructor.Section.SectionCode,
        instructor.Section.Capacity,
        Enrolled = instructor.Section.Enrollments.Count(enrollment => enrollment.EnrollmentStatus.Code == "ENROLLED"),
        WaitlistSize =
            instructor.Section.Enrollments.Count(enrollment => enrollment.EnrollmentStatus.Code == "WAITLIST")
    })
    .Select(section => new InstructorSection(
        SectionCode: section.SectionCode,
        Enrolled: section.Enrolled,
        Capacity: section.Capacity,
        FillPercentage: section.Capacity == 0 ? 0.0 : (double)section.Enrolled / section.Capacity * 100,
        WaitlistSize: section.WaitlistSize
    ))
    .OrderByDescending(section => section.FillPercentage)
    .ThenBy(section => section.SectionCode);

foreach (var section in q06Sections)
{
    Console.WriteLine($"{section.SectionCode} {section.Enrolled}/{section.Capacity} ({section.FillPercentage:F0}%) waitlist {section.WaitlistSize}");
}

// Q07
Console.WriteLine("=== Q7 ===");

var q07Payments = db.PaymentMethodList
    .Select(paymentMethod => new PaymentMethodDetails(
        Name: paymentMethod.Name,
        Total: paymentMethod.Payments.Sum(payment => payment.Amount),
        CurrencyCode: paymentMethod.Payments.FirstOrDefault()?.CurrencyCode ?? "EGP",
        Largest: paymentMethod.Payments.Count == 0 ? 0 : paymentMethod.Payments.Max(payment => payment.Amount)
    ))
    .OrderByDescending(paymentMethodDetails => paymentMethodDetails.Total)
    .ThenBy(paymentMethodDetails => paymentMethodDetails.Name);

foreach (var payment in q07Payments)
{
    Console.WriteLine($"{payment.Name} {payment.Total:N0} {payment.CurrencyCode} largest {payment.Largest:N0}");
}

// Q08
Console.WriteLine("=== Q8 ===");

var q08FreeInstructors = db.InstructorList
    .Where(instructor =>
        !instructor.SectionAssignments.Any(sectionInstructor =>
            sectionInstructor.Section.Term.TermCode == "2026-SPRING"))
    .Select(instructor => new FreeInstructor(
        DepartmentCode: instructor.Department.Code,
        FullName: $"{instructor.User.FirstName} {instructor.User.LastName}",
        AcademicTitle: instructor.AcademicTitle ?? "TBD"
        ))
    .OrderBy(instructor => instructor.FullName);

foreach (var instructor in q08FreeInstructors)
{
    Console.WriteLine($"{instructor.DepartmentCode} {instructor.FullName} ({instructor.AcademicTitle})");
}

// Q09
Console.WriteLine("=== Q09 ===");

const string searchTerm = "data";
var q09MatchingCourses = db.CourseList
    .Where(course => course.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
var q09MatchingPrograms = db.ProgramList
    .Where(program => program.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
var q09MatchingDepartments = db.DepartmentList
    .Where(department => department.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));

var q09MixedResults = q09MatchingCourses
    .Cast<object>()
    .Concat(q09MatchingDepartments.Cast<object>())
    .Concat(q09MatchingPrograms.Cast<object>())
    .ToList();

var q09CoursesTab = q09MixedResults
    .OfType<Course>()
    .Select(course => new CourseTab
    (
        course.Code,
        course.Title
    ))
    .OrderBy(course => course.Code);

Console.WriteLine($"{q09MixedResults.Count} results; Courses tab:");
foreach (var course in q09CoursesTab)
{
    Console.WriteLine($"{course.Code} {course.Title}");
}

// Q10
Console.WriteLine("=== Q10 ===");

var q10PromotedStudents = db.SectionList
    .Where(section => section.Term.TermCode == "2026-SPRING" 
            && section.Capacity > section.Enrollments.Count(enrollment => enrollment.EnrollmentStatus.CountsTowardCapacity))
    .SelectMany(section => section.Enrollments
        .Where(enrollment => enrollment.EnrollmentStatus.Code == "WAITLIST" 
                && enrollment.WaitlistPosition != null)
        .OrderBy(enrollment => enrollment.WaitlistPosition)
        .ThenBy(enrollment => enrollment.Id)
        .Take(1)
    )
    .Select(enrollment => new PromotedStudent(
        SectionId: enrollment.SectionId,
        SectionCode: enrollment.Section.SectionCode,
        StudentNumber: enrollment.Student.StudentNumber,
        WaitlistOrder: enrollment.WaitlistPosition ?? 0
    ))
    .OrderBy(student => student.SectionId);

foreach (var student in q10PromotedStudents)
{
    Console.WriteLine($"{student.SectionCode}: promote {student.StudentNumber} (waitlist #{student.WaitlistOrder})");
}

// Q11
Console.WriteLine("=== Q11 ===");

const int pageSize = 10;
const int pageNumber = 2;
var q11RosterPage = db.SectionList
    .Where(section => section.SectionCode == "CS101-T6-S1")
    .SelectMany(section => section.Enrollments)
    .Where(enrollment => enrollment.EnrollmentStatus.Code == "ENROLLED")
    .OrderBy(enrollment => enrollment.Student.User.LastName)
    .ThenBy(enrollment => enrollment.Student.User.FirstName)
    .ThenBy(enrollment => enrollment.StudentId)
    .Skip((pageNumber - 1) * pageSize)
    .Take(pageSize)
    .Select(enrollment => $"{enrollment.Student.User.LastName}, {enrollment.Student.User.FirstName}");

Console.WriteLine(string.Join(" | ", q11RosterPage));

// Q12
Console.WriteLine("=== Q12 ===");

var q12Invoice = db.InvoiceList.SingleOrDefault(invoice => invoice.InvoiceNumber == "INV-2026-SPRING-S202100014");

if (q12Invoice != null)
{
    var q12InvoiceLines = q12Invoice.Items
        .Select(invoiceItem => new
        {
            invoiceItem.Description,
            LineAmount = invoiceItem.LineAmount ?? invoiceItem.UnitPrice * invoiceItem.Quantity,
        })
        .OrderByDescending(invoiceItem => invoiceItem.LineAmount)
        .ThenBy(invoiceItem => invoiceItem.Description);

    foreach (var invoiceItem in q12InvoiceLines)
    {
        Console.WriteLine($"{invoiceItem.Description} {invoiceItem.LineAmount}");
    }

    Console.WriteLine($"Total {q12Invoice.TotalAmount} Paid {q12Invoice.PaidAmount:F1} Remaining {q12Invoice.TotalAmount - q12Invoice.PaidAmount}");
}

// Q13
Console.WriteLine("=== Q13 ===");

var q13UnpaidInvoiceEmails = db.StudentList
    .Where(student => student.Invoices.Any(invoice => invoice.TotalAmount > invoice.PaidAmount))
    .Select(student => student.User.Email)
    .OrderBy(email => email)
    .Chunk(100);

foreach (var batch in q13UnpaidInvoiceEmails)
{
    if (batch.Length == 0) continue; 
    Console.WriteLine($"batch of {batch.Length}: {batch.First()} .. {batch.Last()}");
}

// Q14
Console.WriteLine("=== Q14 ===");

var q14Student = db.StudentList.SingleOrDefault(student => student.StudentNumber == "S202400059");
var q14Membership = q14Student?.Memberships.FirstOrDefault(membership => membership.IsActive);

if (q14Student is not null && q14Membership is not null)
{
    var q14PassedCourses = q14Student.Enrollments
        .Where(enrollment => enrollment.FinalScore >= enrollment.Section.Course.PassingScore
        )
        .GroupBy(enrollment => enrollment.Section.CourseId)
        .ToDictionary(group => group.Key, group => group.Max(enrollment => enrollment.FinalScore ?? 0m));

    var q14EligibleCourses = q14Membership.Program.ProgramCourses
        .Select(programCourse => programCourse.Course)
        .Where(course => course.IsActive
                         && !q14PassedCourses.ContainsKey(course.Id)
                         && course.Prerequisites.All(prereq =>
                             q14PassedCourses.TryGetValue(prereq.PrerequisiteCourseId, out var score)
                             && score >= prereq.MinimumGradePercent
                         )
        )
        .OrderBy(course => course.Code)
        .Select(course => course.Code);

    Console.WriteLine($"{q14Membership.Program.Code}, passed {q14PassedCourses.Count} courses");
    Console.WriteLine(string.Join(", ", q14EligibleCourses));
}
    
// Q15
Console.WriteLine("=== Q15 ===");

var q15Students = db.StudentList
    .Where(student => student.CurrentGpa < 2.0m)
    .SelectMany(student => student.Enrollments)
    .Where(enrollment => enrollment.Section.Term.TermCode == "2026-SPRING"
                         && enrollment.EnrollmentStatus.Code == "ENROLLED"
                         && enrollment.AttendanceRecords.Any(record => record.AttendanceStatus.Code == "ABSENT")
    )
    .OrderBy(enrollment => enrollment.StudentId)
    .Select(enrollment => new ProbatedStudent(
        StudentNumber: enrollment.Student.StudentNumber,
        Gpa: enrollment.Student.CurrentGpa ?? 0m,
        CourseCode: enrollment.Section.Course.Code
    ))
    .Distinct();

foreach (var student in q15Students)
{
    Console.WriteLine($"{student.StudentNumber} {student.Gpa:F2} {student.CourseCode}");
}

// Q16
Console.WriteLine("=== Q16 ===");

var q16PerfectEnrollments = db.EnrollmentList
    .Where(enrollment => enrollment.Section.Term.TermCode == "2025-SPRING"
                         && enrollment.EnrollmentStatus.Code == "ENROLLED"
                         && enrollment.AttendanceRecords.Count > 0
                         && enrollment.AttendanceRecords.Count == enrollment.Section.AttendanceSessions.Count
                         && enrollment.AttendanceRecords.All(record => record.AttendanceStatus.CountsAsPresent
                                                                       && record.AttendanceStatus.Code != "LATE"
                                                                       && record.MinutesLate == 0
                         )
    )
    .OrderBy(enrollment => enrollment.Id)
    .Select(enrollment => new
    {
        StudentNumber = enrollment.Student.StudentNumber,
        CourseCode = enrollment.Section.Course.Code,
        SessionsNo = enrollment.AttendanceRecords.Count
    });

foreach (var student in q16PerfectEnrollments)
{
    Console.WriteLine($"{student.StudentNumber} {student.CourseCode} ({student.SessionsNo} sessions)");
}

// Q17
Console.WriteLine("=== Q17 ===");

var q17StudentsAtRisk = db.StudentList
    .Where(student => student.CurrentGpa < 2.0m
                      && student.Enrollments.Any(enrollment => enrollment.Section.Term.TermCode == "2026-SPRING"
                                                               && enrollment.EnrollmentStatus.Code == "ENROLLED")
    )
    .Select(student => new
    {
        student.StudentNumber,
        Gpa = student.CurrentGpa,
        TotalDebt = student.Invoices.Sum(invoice => invoice.TotalAmount - invoice.PaidAmount)
    })
    .Where(student => student.TotalDebt > 0)
    .OrderBy(student => student.Gpa)
    .ThenByDescending(student => student.TotalDebt)
    .ThenBy(student => student.StudentNumber);

foreach (var student in q17StudentsAtRisk)
{
    Console.WriteLine($"{student.StudentNumber} GPA {student.Gpa:F2} owes {student.TotalDebt:F1}");
}

// Q18
Console.WriteLine("=== Q18 ===");

var q18HardestCourses = db.EnrollmentList
    .Where(enrollment => enrollment.Section.Term.TermCode == "2025-SPRING" && enrollment.FinalScore != null)
    .GroupBy(enrollment => enrollment.Section.Course.Code)
    .Select(group => new
    {
        CourseCode = group.Key,
        AverageFinalScore = group.Average(enrollment => enrollment.FinalScore ?? 0m),
        HighestScore = group.Max(enrollment => enrollment.FinalScore ?? 0m),
        LowestScore = group.Min(enrollment => enrollment.FinalScore ?? 0m)
    })
    .OrderBy(course => course.AverageFinalScore)
    .ThenBy(course => course.CourseCode)
    .Take(5);

foreach (var course in q18HardestCourses)
{
    Console.WriteLine($"{course.CourseCode} avg {course.AverageFinalScore:F2} min {course.LowestScore:F2} max {course.HighestScore:F2}");
}

// Q19
Console.WriteLine("=== Q19 ===");

var q19StudentTranscript = db.StudentList
    .Where(student => student.StudentNumber == "S202300178")
    .SelectMany(student => student.Enrollments)
    .Where(enrollment => enrollment.FinalScore != null)
    .OrderBy(enrollment => enrollment.Section.Term.StartDate)
    .ThenBy(enrollment => enrollment.Section.Course.Code)
    .Select(enrollment => new
    {
        enrollment.FinalScore,
        enrollment.Section.Course.PassingScore,
        enrollment.Section.Term.TermCode,
        CourseCode = enrollment.Section.Course.Code,
        enrollment.FinalGrade,
        enrollment.Section.Course.CreditHours
    })
    .ToList();

var q19CreditsEarned = q19StudentTranscript
    .Where(enrollment => enrollment.FinalScore >= enrollment.PassingScore)
    ?.Sum(enrollment => enrollment.CreditHours) ?? 0m;

var q19LastTermStudied = q19StudentTranscript.LastOrDefault()?.TermCode ?? "none";

foreach (var enrollment in q19StudentTranscript)
{
    Console.WriteLine($"{enrollment.TermCode} {enrollment.CourseCode} {enrollment.FinalGrade ?? "N/A"} {enrollment.CreditHours}h");
}

Console.WriteLine($"Credits earned: {q19CreditsEarned}h");
Console.WriteLine($"Last term studied: {q19LastTermStudied}");

// Q20
Console.WriteLine("=== Q20 ===");

var q20ExtraSectionCourses = db.SectionList
    .Where(section => section.Term.TermCode == "2026-SPRING")
    .GroupBy(section => section.Course.Code)
    .Where(group =>
        group.All(section => section.Capacity > 0 
                && (decimal)section.Enrollments.Count(enrollment => enrollment.EnrollmentStatus.CountsTowardCapacity) / section.Capacity >= 0.8m
        )
        &&
        group.Any(section => section.Enrollments.Any(enrollment => enrollment.EnrollmentStatus.Code == "WAITLIST"))
    )
    .Select(group => new
    {
        CourseCode = group.Key,
        SectionsNo = group.Count()
    });

foreach (var course in q20ExtraSectionCourses)
{
    Console.WriteLine($"{course.CourseCode}: {course.SectionsNo} sections");
}
    

record InactiveStudent(string StudentNumber, string FullName, DateTime? LastLogin);
record FirstModuleLesson(short SortOrder, string Title, int EstimatedMinutes);
record ZeroStudentSection(string SectionCode, string CourseTitle, short Capacity);
record SeniorInstructor(DateOnly HireDate, string FullName, string Title);
record StudentEnrolledClass(char DayCode, TimeOnly StartTime, TimeOnly EndTime, string CourseCode, string CourseTitle, string Room);
record InstructorSection(string SectionCode, int Enrolled, int Capacity, double FillPercentage, int WaitlistSize);
record PaymentMethodDetails(string Name, decimal Total, string CurrencyCode, decimal Largest);
record FreeInstructor(string DepartmentCode, string FullName, string AcademicTitle);
record CourseTab(string Code, string Title);
record PromotedStudent(long SectionId, string SectionCode, string StudentNumber, int WaitlistOrder);
record ProbatedStudent(string StudentNumber, decimal Gpa, string CourseCode);