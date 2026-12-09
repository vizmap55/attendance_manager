using AttendanceManager.Models;

namespace AttendanceManager.Data;

// data.json에 저장할 데이터 묶음. 이 클래스의 모양이 그대로 파일의 모양이 된다 (설계 4.2)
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
