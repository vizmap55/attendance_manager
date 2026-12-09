using AttendanceManager.Models;

namespace AttendanceManager.Data;

public class AppData
{
    public List<Student> Students
    {
        get; set;
    } = new();

    public List<AttendanceRecord> Records
    {
        get; set;
    } = new();
}
