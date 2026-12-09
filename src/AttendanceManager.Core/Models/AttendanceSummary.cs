namespace AttendanceManager.Models;

public class AttendanceSummary
{
    public int PresentCount
    {
        get; set;
    }
    public int LateCount
    {
        get; set;
    }
    public int AbsentCount
    {
        get; set;
    }
    public int EarlyLeaveCount
    {
        get; set;
    }
    public int TotalCount
    {
        get; set;
    }
    public double? Rate
    {
        get; set;
    }
}