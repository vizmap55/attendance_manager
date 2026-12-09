using AttendanceManager.Models;

namespace AttendanceManager.Services;

public class AttendanceService
{
    private readonly List<AttendanceRecord> _records;

    public AttendanceService(List<AttendanceRecord> records)
    {
        _records = records;
    }

    public bool CanCheckDate(DateOnly date)
    {
        DateOnly today = DateOnly.FromDateTime(DateTime.Today);
        return date <= today;
    }

    public bool Check(int studentId, DateOnly date, AttendanceStatus status)
    {
        if (!CanCheckDate(date) || !Enum.IsDefined(status))
        {
            return false;
        }

        AttendanceRecord? existing = _records.FirstOrDefault(
            r => r.StudentId == studentId && r.Date == date);

        if (existing != null)
        {
            existing.Status = status;
            return true;
        }

        _records.Add(new AttendanceRecord
        {
            StudentId = studentId,
            Date = date,
            Status = status
        });
        return true;
    }

    public List<AttendanceRecord> GetByDate(DateOnly date)
    {
        return _records
            .Where(r => r.Date == date)
            .OrderBy(r => r.StudentId)
            .ToList();
    }

    public List<AttendanceRecord> GetByStudent(int studentId)
    {
        return _records
            .Where(r => r.StudentId == studentId)
            .OrderBy(r => r.Date)
            .ToList();
    }

    public AttendanceSummary GetSummary(int studentId)
    {
        List<AttendanceRecord> studentRecords = GetByStudent(studentId);

        var summary = new AttendanceSummary
        {
            PresentCount = studentRecords.Count(r => r.Status == AttendanceStatus.Present),
            LateCount = studentRecords.Count(r => r.Status == AttendanceStatus.Late),
            AbsentCount = studentRecords.Count(r => r.Status == AttendanceStatus.Absent),
            EarlyLeaveCount = studentRecords.Count(r => r.Status == AttendanceStatus.EarlyLeave),
            TotalCount = studentRecords.Count
        };

        if (summary.TotalCount > 0)
        {
            int attended = summary.PresentCount + summary.LateCount + summary.EarlyLeaveCount;
            summary.Rate = (double)attended / summary.TotalCount * 100;
        }

        return summary;
    }

    public void RemoveByStudent(int studentId)
    {
        _records.RemoveAll(r => r.StudentId == studentId);
    }
}
