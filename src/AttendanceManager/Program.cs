Console.OutputEncoding = System.Text.Encoding.UTF8;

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

// ===== 메뉴 화면 =====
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

// ===== 각 메뉴 기능 (6단계부터 채울 예정) =====
void AddStudent()
{
    Console.WriteLine("[학생 등록] 준비 중입니다.");
}

void ShowStudents()
{
    Console.WriteLine("[학생 목록] 준비 중입니다.");
}

void RenameStudent()
{
    Console.WriteLine("[학생 이름 수정] 준비 중입니다.");
}

void RemoveStudent()
{
    Console.WriteLine("[학생 삭제] 준비 중입니다.");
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