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

    // 해당 학생의 출석 기록을 모두 삭제한다 (R-06)
    public void RemoveByStudent(int studentId)
    {
        _records.RemoveAll(r => r.StudentId == studentId);
    }
}
