using AttendanceManager.Models;
using AttendanceManager.Services;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var students = new List<Student>();
var studentService = new StudentService(students);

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

    // TODO (R-06): AttendanceService를 만든 뒤, 이 학생의 출석 기록도 함께 삭제하기

    Console.WriteLine($"{student.Id}번 {student.Name} 학생을 삭제했습니다.");
}

void CheckAttendance()
{
    Console.WriteLine("[출석 체크] 준비 중입니다.");
}

void ShowAttendanceByDate()
{
    Console.WriteLine("[날짜별 출석 조회] 준비 중입니다.");
}

void ShowAttendanceByStudent()
{
    Console.WriteLine("[학생별 출석 조회] 준비 중입니다.");
}

void ShowStatistics()
{
    Console.WriteLine("[출석 통계] 준비 중입니다.");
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