using AttendanceManager.Models;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("===== 모델 테스트 =====");

var student = new Student
{
    Id = 1,
    Name = "이창훈"
};

var record = new AttendanceRecord
{
    StudentId = student.Id,
    Date = new DateOnly(2026, 12, 9),
    Status = AttendanceStatus.Present
};
Console.WriteLine($"출석 기록: {record.StudentId}번, {record.Date:yyyy-MM-dd}");

var summary = new AttendanceSummary
{
    PresentCount = 9,
    LateCount = 1,
    TotalCount = 10,
    Rate = 100.0
};
Console.WriteLine($"출석률: {summary.Rate}%");

var empty = new AttendanceSummary();
if (empty.Rate == null)
{
    Console.WriteLine("기록 없는 학생의 출석률: 기록 없음");
}