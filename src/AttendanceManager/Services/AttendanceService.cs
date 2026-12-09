using AttendanceManager.Models;

namespace AttendanceManager.Services;

public class AttendanceService
{
    private readonly List<AttendanceRecord> _records;

    public AttendanceService(List<AttendanceRecord> records)
    {
        _records = records;
    }

    // 출석 체크할 수 있는 날짜인지 확인한다. 미래 날짜면 false (R-05)
    public bool CanCheckDate(DateOnly date)
    {
        DateOnly today = DateOnly.FromDateTime(DateTime.Today);
        return date <= today;
    }

    // 출석을 기록한다. 같은 학생·같은 날짜의 기록이 있으면 상태만 수정한다 (F-05, R-03)
    // 미래 날짜이거나 정의되지 않은 상태 값이면 false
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

    // 해당 날짜의 출석 기록을 학생 번호순으로 돌려준다 (F-06)
    public List<AttendanceRecord> GetByDate(DateOnly date)
    {
        return _records
            .Where(r => r.Date == date)
            .OrderBy(r => r.StudentId)
            .ToList();
    }

    // 해당 학생의 출석 기록을 날짜순으로 돌려준다 (F-07)
    public List<AttendanceRecord> GetByStudent(int studentId)
    {
        return _records
            .Where(r => r.StudentId == studentId)
            .OrderBy(r => r.Date)
            .ToList();
    }

    // 해당 학생의 출석 통계를 계산한다 (F-08)
    // 저장된 기록만 센다. 체크하지 않은 날은 결석으로 치지 않는다 (R-04)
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

        // R-07: 출석률 = (출석 + 지각 + 조퇴) ÷ 기록 수 × 100. 기록이 없으면 null(기록 없음)
        if (summary.TotalCount > 0)
        {
            int attended = summary.PresentCount + summary.LateCount + summary.EarlyLeaveCount;
            summary.Rate = (double)attended / summary.TotalCount * 100;
        }

        return summary;
    }

    // 해당 학생의 출석 기록을 모두 삭제한다 (R-06)
    public void RemoveByStudent(int studentId)
    {
        _records.RemoveAll(r => r.StudentId == studentId);
    }
}
