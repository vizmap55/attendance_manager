namespace AttendanceManager.Models;

public class AttendanceRecord
{
    public int StudentId
    {
        get; set;
    }
    public DateOnly Date
    {
        get; set;
    }
    public AttendanceStatus Status
    {
        get; set;
    }
}