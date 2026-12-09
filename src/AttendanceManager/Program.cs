using AttendanceManager.Data;
using AttendanceManager.Models;
using AttendanceManager.Services;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// 시작할 때 파일에서 데이터를 불러와 두 Service에 넘긴다 (설계 2.5, F-09)
// 저장 위치는 기본값(사용자 데이터 폴더)을 쓰고, 실행할 때 경로를 주면 그 파일을 쓴다
//   예: dotnet run --project src/AttendanceManager -- test-data.json
string dataFilePath = args.Length > 0 ? args[0] : JsonStorage.DefaultFilePath;

// 같은 파일을 쓰는 프로그램(WinForms 버전 포함)이 이미 켜져 있으면 실행하지 않는다.
// 둘 다 켜져 있으면 나중에 저장한 쪽이 다른 쪽의 변경 내용을 덮어쓰기 때문이다.
using DataFileLock? fileLock = DataFileLock.TryAcquire(dataFilePath);
if (fileLock == null)
{
    Console.WriteLine("출석 관리 프로그램이 이미 실행 중입니다. (콘솔 버전과 창 버전은 같은 파일을 쓰므로 동시에 실행할 수 없습니다)");
    Console.WriteLine("실행 중인 프로그램을 닫은 뒤 다시 실행해 주세요.");
    return;
}

var storage = new JsonStorage(dataFilePath);
AppData data = storage.Load();
Console.WriteLine($"데이터 파일: {Path.GetFullPath(storage.FilePath)}");

if (storage.BackupPath != null)
{
    Console.WriteLine($"저장 파일이 손상되어 빈 데이터로 시작합니다. 기존 파일은 {storage.BackupPath}에 보관했습니다.");
}

var studentService = new StudentService(data.Students);
var attendanceService = new AttendanceService(data.Records);

while (true)
{
    ShowMenu();
    string? input = Console.ReadLine();

    if (input == null || input == "0")
    {
        Console.WriteLine("프로그램을 종료합니다.");
        break;
    }

    switch (input)
    {
        case "1":
            AddStudent();
            break;
        case "2":
            ShowStudents();
            break;
        case "3":
            RenameStudent();
            break;
        case "4":
            RemoveStudent();
            break;
        case "5":
            CheckAttendance();
            break;
        case "6":
            ShowAttendanceByDate();
            break;
        case "7":
            ShowAttendanceByStudent();
            break;
        case "8":
            ShowStatistics();
            break;
        default:
            Console.WriteLine("잘못된 입력입니다. 0~8 사이의 번호를 입력해 주세요.");
            break;
    }
}

void ShowMenu()
{
    Console.WriteLine();
    Console.WriteLine("===== 학생 출석 관리 =====");
    Console.WriteLine("1. 학생 등록");
    Console.WriteLine("2. 학생 목록");
    Console.WriteLine("3. 학생 이름 수정");
    Console.WriteLine("4. 학생 삭제");
    Console.WriteLine("5. 출석 체크");
    Console.WriteLine("6. 날짜별 출석 조회");
    Console.WriteLine("7. 학생별 출석 조회");
    Console.WriteLine("8. 출석 통계");
    Console.WriteLine("0. 종료");
    Console.Write("선택 > ");
}

void AddStudent()
{
    Console.WriteLine("[학생 등록]");
    Console.Write("이름: ");
    string name = Console.ReadLine() ?? "";

    Student? student = studentService.Add(name);

    if (student == null)
    {
        Console.WriteLine("이름이 비어 있어 등록하지 못했습니다.");
        return;
    }

    SaveData();
    Console.WriteLine($"{student.Id}번 {student.Name} 학생이 등록되었습니다.");
}

void ShowStudents()
{
    Console.WriteLine("[학생 목록]");

    List<Student> allStudents = studentService.GetAll();

    if (allStudents.Count == 0)
    {
        Console.WriteLine("등록된 학생이 없습니다.");
        return;
    }

    PrintStudents(allStudents);
    Console.WriteLine($"총 {allStudents.Count}명");
}

void RenameStudent()
{
    Console.WriteLine("[학생 이름 수정]");

    List<Student> allStudents = studentService.GetAll();

    if (allStudents.Count == 0)
    {
        Console.WriteLine("등록된 학생이 없습니다.");
        return;
    }

    PrintStudents(allStudents);

    int? id = ReadNumber("학생 번호 (취소: Enter): ");
    if (id == null)
    {
        Console.WriteLine("취소했습니다.");
        return;
    }

    Student? student = studentService.FindById(id.Value);
    if (student == null)
    {
        Console.WriteLine("없는 번호입니다.");
        return;
    }

    string oldName = student.Name;
    Console.Write("새 이름: ");
    string newName = Console.ReadLine() ?? "";

    if (!studentService.Rename(id.Value, newName))
    {
        Console.WriteLine("이름이 비어 있어 수정하지 못했습니다.");
        return;
    }

    SaveData();
    Console.WriteLine($"{student.Id}번 학생의 이름을 '{oldName}'에서 '{student.Name}'(으)로 수정했습니다.");
}

void RemoveStudent()
{
    Console.WriteLine("[학생 삭제]");

    List<Student> allStudents = studentService.GetAll();

    if (allStudents.Count == 0)
    {
        Console.WriteLine("등록된 학생이 없습니다.");
        return;
    }

    PrintStudents(allStudents);

    int? id = ReadNumber("학생 번호 (취소: Enter): ");
    if (id == null)
    {
        Console.WriteLine("취소했습니다.");
        return;
    }

    Student? student = studentService.FindById(id.Value);
    if (student == null)
    {
        Console.WriteLine("없는 번호입니다.");
        return;
    }

    studentService.Remove(student.Id);
    attendanceService.RemoveByStudent(student.Id);   // R-06: 출석 기록도 함께 삭제
    SaveData();

    Console.WriteLine($"{student.Id}번 {student.Name} 학생과 출석 기록을 삭제했습니다.");
}

void CheckAttendance()
{
    Console.WriteLine("[출석 체크]");

    // 1. 학생이 없으면 끝낸다
    List<Student> allStudents = studentService.GetAll();

    if (allStudents.Count == 0)
    {
        Console.WriteLine("등록된 학생이 없습니다.");
        return;
    }

    // 2~3. 날짜를 입력받는다. 미래 날짜면 다시 입력받는다 (R-05)
    DateOnly date;
    while (true)
    {
        DateOnly? inputDate = ReadDate("날짜 입력 (yyyy-MM-dd, 엔터 = 오늘): ");
        if (inputDate == null)
        {
            Console.WriteLine("취소했습니다.");
            return;
        }

        if (attendanceService.CanCheckDate(inputDate.Value))
        {
            date = inputDate.Value;
            break;
        }

        Console.WriteLine("미래 날짜는 출석 체크할 수 없습니다.");
    }

    // 4~5. 학생마다 출석 상태를 입력받아 기록한다. 같은 날짜의 기록이 있으면 수정된다 (R-03)
    Console.WriteLine($"{date:yyyy-MM-dd} 출석 체크  (1)출석 (2)지각 (3)결석 (4)조퇴");

    foreach (Student student in allStudents)
    {
        AttendanceStatus? status = ReadStatus($"{student.Id}번 {student.Name} > ");
        if (status == null)
        {
            SaveData();   // 중단해도 이미 입력한 학생의 기록은 저장한다
            Console.WriteLine("출석 체크를 중단했습니다. 입력한 학생까지만 기록되었습니다.");
            return;
        }

        attendanceService.Check(student.Id, date, status.Value);
    }

    // 6~7. 저장하고 완료 메시지를 출력한다
    SaveData();
    Console.WriteLine("출석 체크가 완료되었습니다.");
}

void ShowAttendanceByDate()
{
    Console.WriteLine("[날짜별 출석 조회]");

    DateOnly? date = ReadDate("날짜 입력 (yyyy-MM-dd, 엔터 = 오늘): ");
    if (date == null)
    {
        Console.WriteLine("취소했습니다.");
        return;
    }

    List<AttendanceRecord> dayRecords = attendanceService.GetByDate(date.Value);

    if (dayRecords.Count == 0)
    {
        Console.WriteLine($"{date.Value:yyyy-MM-dd}의 출석 기록이 없습니다.");
        return;
    }

    Console.WriteLine($"{date.Value:yyyy-MM-dd} 출석 현황");
    Console.WriteLine(PadDisplay("번호", 6) + PadDisplay("이름", 10) + "상태");

    foreach (AttendanceRecord record in dayRecords)
    {
        string name = studentService.FindById(record.StudentId)?.Name ?? "(알 수 없음)";
        Console.WriteLine(PadDisplay($"{record.StudentId}", 6) + PadDisplay(name, 10) + ToKorean(record.Status));
    }
}

void ShowAttendanceByStudent()
{
    Console.WriteLine("[학생별 출석 조회]");

    List<Student> allStudents = studentService.GetAll();

    if (allStudents.Count == 0)
    {
        Console.WriteLine("등록된 학생이 없습니다.");
        return;
    }

    PrintStudents(allStudents);

    int? id = ReadNumber("학생 번호 (취소: Enter): ");
    if (id == null)
    {
        Console.WriteLine("취소했습니다.");
        return;
    }

    Student? student = studentService.FindById(id.Value);
    if (student == null)
    {
        Console.WriteLine("없는 번호입니다.");
        return;
    }

    List<AttendanceRecord> studentRecords = attendanceService.GetByStudent(student.Id);

    Console.WriteLine($"{student.Id}번 {student.Name} 출석 기록");

    if (studentRecords.Count == 0)
    {
        Console.WriteLine("출석 기록이 없습니다.");
        return;
    }

    foreach (AttendanceRecord record in studentRecords)
    {
        Console.WriteLine($"{record.Date:yyyy-MM-dd}  {ToKorean(record.Status)}");
    }
}

void ShowStatistics()
{
    Console.WriteLine("[출석 통계]");

    List<Student> allStudents = studentService.GetAll();

    if (allStudents.Count == 0)
    {
        Console.WriteLine("등록된 학생이 없습니다.");
        return;
    }

    Console.WriteLine(
        PadDisplay("번호", 6) + PadDisplay("이름", 10) +
        PadDisplay("출석", 6) + PadDisplay("지각", 6) + PadDisplay("결석", 6) + PadDisplay("조퇴", 6) +
        "출석률");

    foreach (Student student in allStudents)
    {
        AttendanceSummary summary = attendanceService.GetSummary(student.Id);

        // R-07: 기록이 없으면 0%가 아니라 "기록 없음"
        string rateText = "기록 없음";
        if (summary.Rate != null)
        {
            rateText = $"{summary.Rate.Value:F1}%";
        }

        Console.WriteLine(
            PadDisplay($"{student.Id}", 6) + PadDisplay(student.Name, 10) +
            PadDisplay($"{summary.PresentCount}", 6) + PadDisplay($"{summary.LateCount}", 6) +
            PadDisplay($"{summary.AbsentCount}", 6) + PadDisplay($"{summary.EarlyLeaveCount}", 6) +
            rateText);
    }
}

// ===== 저장 =====

// 데이터를 파일에 저장한다. 실패해도 프로그램은 멈추지 않고 안내만 한다 (NF-01)
void SaveData()
{
    try
    {
        storage.Save(data);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"저장하지 못했습니다: {ex.Message}");
    }
}

// ===== 입력/출력 도우미 =====

// 학생 목록을 "1번 김민준" 모양으로 출력한다
void PrintStudents(List<Student> list)
{
    foreach (Student student in list)
    {
        Console.WriteLine($"{student.Id}번 {student.Name}");
    }
}

// 출석 상태를 화면에 보여줄 한글로 바꾼다 (설계 2.5)
string ToKorean(AttendanceStatus status)
{
    return status switch
    {
        AttendanceStatus.Present => "출석",
        AttendanceStatus.Late => "지각",
        AttendanceStatus.Absent => "결석",
        AttendanceStatus.EarlyLeave => "조퇴",
        _ => "알 수 없음"
    };
}

// 표의 칸을 맞추기 위해 글자 뒤에 공백을 채운다.
// 콘솔에서 한글은 영어·숫자보다 2배 넓게 보이므로 한글 한 글자를 2칸으로 센다.
string PadDisplay(string text, int width)
{
    int displayWidth = 0;
    foreach (char c in text)
    {
        displayWidth += c >= 'ᄀ' ? 2 : 1;
    }

    int spaces = Math.Max(width - displayWidth, 1);
    return text + new string(' ', spaces);
}

// 숫자를 입력받는다. 숫자가 아니면 다시 묻고, Enter만 누르면 취소(null)한다 (NF-02)
int? ReadNumber(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? text = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        if (int.TryParse(text, out int number))
        {
            return number;
        }

        Console.WriteLine("숫자를 입력해 주세요.");
    }
}

// 날짜를 yyyy-MM-dd 형식으로 입력받는다. Enter만 누르면 오늘 날짜. 형식이 틀리면 다시 묻는다 (NF-02)
// 입력이 끝나 버리면(null) 취소로 본다
DateOnly? ReadDate(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? text = Console.ReadLine();

        if (text == null)
        {
            return null;
        }

        if (string.IsNullOrWhiteSpace(text))
        {
            return DateOnly.FromDateTime(DateTime.Today);
        }

        if (DateOnly.TryParseExact(text.Trim(), "yyyy-MM-dd", out DateOnly date))
        {
            return date;
        }

        Console.WriteLine("날짜 형식이 올바르지 않습니다. 예: 2026-12-09");
    }
}

// 출석 상태를 1~4 숫자로 입력받는다. 범위를 벗어나면 다시 묻는다 (NF-02)
// 입력이 끝나 버리면(null) 취소로 본다
AttendanceStatus? ReadStatus(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? text = Console.ReadLine();

        if (text == null)
        {
            return null;
        }

        if (int.TryParse(text, out int number) && Enum.IsDefined((AttendanceStatus)number))
        {
            return (AttendanceStatus)number;
        }

        Console.WriteLine("1~4 중에서 입력해 주세요.");
    }
}