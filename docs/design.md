# 설계 문서

> 문서 버전: v2.0 (2026-12-09) — WinForms 화면 추가, 프로젝트를 Core / 콘솔 / WinForms 3개로 나눔, 저장 위치를 사용자 데이터 폴더로 변경
> 관련 문서: [요구사항 정의서](requirements.md)

## 1. 전체 구조

### 1.1 계층 구조

프로그램을 화면, 업무 규칙(Services), 저장(Data), 데이터 모양(Models)으로 나눈다. 화면은 콘솔과 WinForms 두 가지이고, 둘 다 같은 Core를 사용한다. 화살표는 "사용한다"는 뜻이다.

```mermaid
flowchart TD
    subgraph Core["AttendanceManager.Core (공통 라이브러리)"]
        S["Services<br/>업무 규칙"]
        D["Data<br/>파일 저장"]
        M["Models<br/>데이터의 모양"]
    end
    C["콘솔 화면<br/>AttendanceManager"] --> S
    W["WinForms 화면<br/>AttendanceManager.WinForms"] --> S
    C --> D
    W --> D
    S --> M
    D --> M
```

### 1.2 프로젝트 구조

```
src/
├─ AttendanceManager.Core/        공통 라이브러리
│  ├─ Models/                     데이터의 모양 (학생, 출석 기록, 통계 결과)
│  ├─ Services/                   업무 규칙 (등록, 출석 체크, 통계)
│  └─ Data/                       파일 저장과 불러오기
├─ AttendanceManager/             콘솔 화면 (Program.cs)
└─ AttendanceManager.WinForms/    Windows 창 화면 (MainForm)
```

| 프로젝트 | 종류 | 대상 프레임워크 | 참조 |
|---|---|---|---|
| `AttendanceManager.Core` | 클래스 라이브러리 | `net10.0` | 없음 |
| `AttendanceManager` | 콘솔 앱 | `net10.0` | Core |
| `AttendanceManager.WinForms` | Windows Forms 앱 | `net10.0-windows` | Core |

- Core는 화면을 모르므로 운영체제와 관계없는 `net10.0`으로 둔다. Windows 전용인 것은 WinForms 프로젝트 하나뿐이다.

### 1.3 역할 분담 원칙

| 검사 종류 | 담당 | 예시 |
|---|---|---|
| 입력 형식 검사 | 화면 (Program.cs, MainForm) | 숫자 칸에 문자 입력, 날짜 형식 오류 |
| 업무 규칙 검사 | Services | 빈 이름 (F-01), 미래 날짜 (R-05), 하루 한 기록 (R-03) |

> **Services와 Data는 `Console`도, 창(Form)도 사용하지 않는다. 화면 입출력은 화면 프로젝트만 담당한다.**
>
> 그래서 v2.0에서 WinForms 화면을 추가할 때 Models와 Services 코드는 한 줄도 바꾸지 않고 Core 프로젝트로 옮기기만 했다. Data에는 두 화면이 같은 파일을 쓰도록 기본 저장 위치(`JsonStorage.DefaultFilePath`)만 추가했다.

## 2. 클래스 설계

### 2.1 클래스 목록

| 클래스 | 위치 | 역할 |
|---|---|---|
| `AttendanceStatus` | Core / Models | 출석 상태 enum (출석, 지각, 결석, 조퇴) |
| `Student` | Core / Models | 학생 한 명 |
| `AttendanceRecord` | Core / Models | 출석 기록 한 건 |
| `AttendanceSummary` | Core / Models | 학생 한 명의 출석 통계 결과 |
| `StudentService` | Core / Services | 학생 등록, 조회, 이름 수정, 삭제 |
| `AttendanceService` | Core / Services | 출석 체크, 조회, 통계 |
| `AppData` | Core / Data | 파일에 저장할 데이터 묶음 |
| `JsonStorage` | Core / Data | `data.json` 저장과 불러오기 |
| `DataFileLock` | Core / Data | 같은 데이터 파일을 쓰는 프로그램이 동시에 두 개 실행되지 않게 막는 잠금 |
| `Program` | 콘솔 | 콘솔 화면 (메뉴, 입력, 출력) |
| `MainForm` | WinForms | Windows 창 화면 (탭 4개) |

### 2.2 Models

#### AttendanceStatus (enum)

| 값 | 숫자 | 의미 |
|---|---|---|
| `Present` | 1 | 출석 |
| `Late` | 2 | 지각 |
| `Absent` | 3 | 결석 |
| `EarlyLeave` | 4 | 조퇴 |

- 숫자를 1부터 지정해 화면의 `(1)출석 (2)지각 (3)결석 (4)조퇴` 입력 번호와 일치시킨다.

#### Student

| 속성 | 타입 | 설명 | 관련 |
|---|---|---|---|
| `Id` | `int` | 학생 번호, 자동 부여 | R-01 |
| `Name` | `string` | 이름 (중복 허용, 수정 가능) | R-02, R-08 |

#### AttendanceRecord

| 속성 | 타입 | 설명 | 관련 |
|---|---|---|---|
| `StudentId` | `int` | 어느 학생의 기록인지 | |
| `Date` | `DateOnly` | 출석 날짜 | |
| `Status` | `AttendanceStatus` | 출석 상태 | R-09 |

**설계 이유**
- **`Student` 객체 대신 `StudentId`를 저장한다.** 이름을 수정할 때(R-08) 학생 정보 한 곳만 바꾸면 되고, 파일에 학생 정보가 중복 저장되지 않는다.
- **`DateTime` 대신 `DateOnly`를 사용한다.** 출석에는 시간이 필요 없으며, 시간 정보가 섞이면 같은 날짜인지 비교할 때 오류가 생길 수 있다.

#### AttendanceSummary

| 속성 | 타입 | 설명 | 관련 |
|---|---|---|---|
| `PresentCount` | `int` | 출석 횟수 | |
| `LateCount` | `int` | 지각 횟수 | |
| `AbsentCount` | `int` | 결석 횟수 | |
| `EarlyLeaveCount` | `int` | 조퇴 횟수 | |
| `TotalCount` | `int` | 전체 기록 수 | R-04 |
| `Rate` | `double?` | 출석률(%). 기록이 없으면 `null` | R-07 |

**설계 이유**
- 통계는 여러 값을 한 번에 돌려줘야 하므로 결과를 담는 클래스를 따로 둔다.
- `Rate`를 `double?`로 정해 "기록 없음"(`null`)과 "출석률 0%"(`0.0`)를 구분한다.

### 2.3 Services

#### StudentService

생성자에서 `List<Student>`를 받는다.

| 메서드 | 반환 타입 | 설명 | 관련 |
|---|---|---|---|
| `Add(string name)` | `Student?` | 학생 등록. 빈 이름이면 `null` | F-01, R-01 |
| `GetAll()` | `List<Student>` | 번호순 학생 목록 | F-02 |
| `FindById(int id)` | `Student?` | 번호로 학생 찾기. 없으면 `null` | |
| `Rename(int id, string newName)` | `bool` | 이름 수정. 없는 번호이거나 빈 이름이면 `false` | F-03, R-08 |
| `Remove(int id)` | `bool` | 학생 삭제. 없는 번호면 `false` | F-04 |

#### AttendanceService

생성자에서 `List<AttendanceRecord>`를 받는다.

| 메서드 | 반환 타입 | 설명 | 관련 |
|---|---|---|---|
| `CanCheckDate(DateOnly date)` | `bool` | 출석 체크 가능한 날짜인지 확인. 미래 날짜면 `false` | R-05 |
| `Check(int studentId, DateOnly date, AttendanceStatus status)` | `bool` | 기록이 있으면 상태 수정, 없으면 추가. 미래 날짜면 `false` | F-05, R-03 |
| `GetByDate(DateOnly date)` | `List<AttendanceRecord>` | 해당 날짜의 기록 (학생 번호순) | F-06 |
| `GetByStudent(int studentId)` | `List<AttendanceRecord>` | 해당 학생의 기록 (날짜순) | F-07 |
| `GetSummary(int studentId)` | `AttendanceSummary` | 해당 학생의 출석 통계 | F-08, R-07 |
| `RemoveByStudent(int studentId)` | `void` | 해당 학생의 기록 모두 삭제 | R-06 |

**반환 타입 규칙**
- 실패할 수 있는 작업은 `bool` 또는 `null`로 결과만 알려준다.
- 안내 메시지는 결과를 받은 화면(Program.cs, MainForm)이 보여 준다. (1.3 역할 분담 원칙)

### 2.4 Data

#### AppData

| 속성 | 타입 | 설명 |
|---|---|---|
| `Students` | `List<Student>` | 전체 학생 |
| `Records` | `List<AttendanceRecord>` | 전체 출석 기록 |

#### JsonStorage

생성자에서 저장 파일 경로(`string filePath`)를 받는다.

| 메서드 | 반환 타입 | 설명 | 관련 |
|---|---|---|---|
| `Load()` | `AppData` | 파일에서 불러오기. 파일이 없으면 빈 `AppData` 반환. 내용이 깨졌으면 `data.json.bak`으로 백업한 뒤 빈 `AppData` 반환. 빈 항목(`null`)은 건너뛰고, 빈 이름(`null`)은 `""`로 바꿈 | F-09, NF-01, NF-02 |
| `Save(AppData data)` | `void` | 파일에 저장 | F-09, NF-01 |

| 속성 | 타입 | 설명 |
|---|---|---|
| `DefaultFilePath` (static) | `string` | 기본 저장 위치. `%LOCALAPPDATA%\AttendanceManager\data.json` (4.1) |
| `FilePath` | `string` | 이 객체가 사용하는 저장 파일 경로 |
| `BackupPath` | `string?` | 마지막 `Load()`에서 깨진 파일을 백업했다면 그 경로. 문제가 없으면 `null` |

**설계 이유**
- 깨진 파일을 그냥 빈 데이터로 덮어쓰면 기존 기록을 되살릴 방법이 없다. 그래서 덮어쓰기 전에 백업해 둔다.
- Data는 화면을 쓰지 않으므로(1.3), 백업 사실은 `BackupPath`로 알려주고 안내 메시지는 화면이 보여 준다.
- `Save()`는 저장 폴더가 없으면 먼저 만든다. 처음 실행할 때 `%LOCALAPPDATA%\AttendanceManager` 폴더가 아직 없기 때문이다.

#### DataFileLock

| 메서드 | 반환 타입 | 설명 | 관련 |
|---|---|---|---|
| `TryAcquire(string dataFilePath)` (static) | `DataFileLock?` | 그 데이터 파일의 잠금을 얻는다. 다른 프로그램이 이미 잠가 두었으면 `null` | NF-04 |
| `Dispose()` | `void` | 잠금을 푼다. 프로그램이 끝날 때 `using`으로 자동 호출 | |

**설계 이유**
- 두 프로그램이 같은 파일을 동시에 열어 두면 각자 처음 읽은 데이터를 들고 있다가 통째로 저장하므로, 나중에 저장한 쪽이 다른 쪽에서 바꾼 내용을 덮어쓴다. 그래서 같은 파일을 쓰는 프로그램은 한 번에 하나만 실행한다.
- 운영체제가 관리하는 이름 붙은 잠금(`Mutex`)을 쓴다. 잠금 이름은 파일 경로로 만들기 때문에, 다른 파일을 쓰는 프로그램(예: 테스트용 파일)은 막지 않는다. 프로그램이 비정상 종료되어도 운영체제가 잠금을 풀어 준다.

### 2.5 콘솔 화면 (Program.cs)

- 시작할 때 `JsonStorage.Load()`로 데이터를 불러와 `AppData.Students`는 `StudentService`에, `AppData.Records`는 `AttendanceService`에 넘긴다.
- 저장 위치는 `JsonStorage.DefaultFilePath`를 쓴다. 실행할 때 경로를 주면(`args[0]`) 그 파일을 쓴다. 실제 데이터를 건드리지 않고 테스트할 때 사용한다.
- 데이터를 불러오기 전에 `DataFileLock.TryAcquire()`로 잠금을 얻는다. 같은 파일을 쓰는 프로그램이 이미 실행 중이면 안내만 하고 끝낸다. (NF-04)
- 메뉴를 출력하고 선택을 받는다.
- 입력 형식(숫자, 날짜)을 검사하고, 잘못되면 안내 후 다시 입력받는다. (NF-02)
- Service가 돌려준 결과(`bool`, `null`)를 보고 안내 메시지를 출력한다.
- 데이터를 바꾸는 작업이 끝나면 `JsonStorage.Save()`를 호출한다.
- 출석 상태(`AttendanceStatus`)를 화면에 표시할 때 한글(출석, 지각, 결석, 조퇴)로 바꿔 출력한다.
- 한글이 깨지지 않도록 콘솔 출력 인코딩을 UTF-8로 설정한다. (NF-03)

반복되는 입력·출력은 도우미 함수로 모아서, 같은 규칙이 모든 메뉴에서 똑같이 지켜지게 한다.

| 함수 | 하는 일 | 관련 |
|---|---|---|
| `ReadNumber(prompt)` | 숫자 입력. 숫자가 아니면 다시 묻고, Enter만 누르면 취소(`null`) | NF-02 |
| `ReadDate(prompt)` | `yyyy-MM-dd` 날짜 입력. Enter만 누르면 오늘, 형식이 틀리면 다시 묻기 | NF-02 |
| `ReadStatus(prompt)` | 출석 상태 1~4 입력. 범위를 벗어나면 다시 묻기 | NF-02, R-09 |
| `PrintStudents(list)` | 학생 목록을 `1번 김민준` 모양으로 출력 | |
| `ToKorean(status)` | 출석 상태를 한글로 변환 | |
| `PadDisplay(text, width)` | 표의 칸 맞추기. 콘솔에서 2칸을 차지하는 한글은 2칸으로 계산 | NF-03 |
| `SaveData()` | `JsonStorage.Save()` 호출. 실패하면 멈추지 않고 안내만 출력 | NF-01 |

- 입력 중에 입력 자체가 끝나 버리면(`Console.ReadLine()`이 `null`) 취소로 처리해 무한 반복을 막는다.

### 2.6 WinForms 화면 (MainForm)

| 파일 | 내용 |
|---|---|
| `MainForm.Designer.cs` | 화면 배치 (버튼, 표, 탭의 위치와 크기). Visual Studio 디자이너가 읽고 고치는 파일 |
| `MainForm.cs` | 버튼을 눌렀을 때 하는 일 (이벤트 처리) |
| `Program.cs` | 프로그램 시작. `DataFileLock`으로 잠금을 얻은 뒤 `new MainForm(JsonStorage.DefaultFilePath)`로 창을 연다. 이미 실행 중이면 안내 창만 띄우고 끝낸다 |

- 생성자에서 콘솔과 같은 방식으로 `JsonStorage.Load()` → `StudentService`, `AttendanceService`를 만든다.
- 콘솔은 위에서 아래로 차례대로 실행되지만, WinForms는 **이벤트 방식**이다. 버튼 클릭, 날짜 변경, 탭 변경 같은 일이 생기면 연결된 함수(`btnAdd_Click` 등)가 실행된다.

**입력 형식 검사 방법 (콘솔과 비교)**

WinForms는 잘못된 값을 입력할 수 없는 컨트롤을 써서, 형식 오류가 아예 생기지 않게 한다.

| 입력 | 콘솔 | WinForms |
|---|---|---|
| 날짜 | `ReadDate`: 형식이 틀리면 다시 묻기 | 날짜 선택 상자(`DateTimePicker`). 달력에서 고르므로 형식 오류가 없음. 선택할 수 있는 마지막 날짜(`MaxDate`)를 오늘로 정해 미래 날짜를 막음 (R-05) |
| 출석 상태 | `ReadStatus`: 1~4가 아니면 다시 묻기 | 표 안의 목록 상자에서 출석·지각·결석·조퇴 중 고름. 비워 두면 저장하지 않음 (R-04) |
| 학생 선택 | `ReadNumber`: 번호 입력 | 학생 목록 표에서 클릭, 또는 `1번 김민준` 모양의 선택 상자에서 고름 (R-02) |
| 이름 | 빈 이름이면 안내 | 같음 |

**안내 방법**
- 결과와 안내는 창 아래쪽 안내 줄(`lblMessage`)에 보여 준다.
- 메시지 상자(팝업)는 두 곳만 쓴다. 학생 삭제 확인(출석 기록도 지워지므로, R-06)과 손상된 저장 파일 알림이다.

**표를 다시 그리는 시점**

| 언제 | 다시 그리는 것 |
|---|---|
| 학생을 등록·수정·삭제한 뒤 | 학생 목록, 출석 체크 표, 학생 선택 상자 |
| 출석 체크 날짜를 바꾸거나 저장한 뒤 | 출석 체크 표 (그 날짜에 이미 체크한 상태를 미리 채움, R-03) |
| 출석 조회·출석 통계 탭을 열 때 | 그 탭의 표 |

- 출석 체크 표는 탭을 바꿔도 다시 그리지 않는다. 그래서 저장하기 전에 다른 탭을 보고 와도 고르던 상태가 남아 있다.
- 사용자가 머리글을 눌러 정렬해 두었으면, 표를 다시 채운 뒤에도 같은 기준으로 다시 정렬한다 (`KeepSortOrder`).
- 출석률은 표에 글자가 아니라 숫자(`double?`)로 넣는다. 글자로 넣으면 `"100.0%"`가 `"33.3%"`보다 앞에 오는 식으로 정렬이 틀리기 때문이다. 표시 모양은 표 설정으로 정한다: 소수 첫째 자리(`F1`), 값이 없으면 "기록 없음" (R-07)

**도우미 함수**

| 함수 | 하는 일 | 관련 |
|---|---|---|
| `ToKorean(status)` | 출석 상태를 한글로 변환 | |
| `FromKorean(text)` | 표에서 고른 한글을 출석 상태로 변환. 빈칸이면 `null` | R-04 |
| `SaveData()` | `JsonStorage.Save()` 호출. 실패하면 멈추지 않고 안내 줄에 표시하고 `false` 반환 | NF-01 |
| `ShowMessage(text)` | 안내 줄에 메시지 표시 | |
| `KeepSortOrder(grid)` | 사용자가 정해 둔 정렬 기준으로 표를 다시 정렬 | |

## 3. 클래스 다이어그램

```mermaid
classDiagram
    class AttendanceStatus {
        <<enumeration>>
        Present
        Late
        Absent
        EarlyLeave
    }
    class Student {
        +int Id
        +string Name
    }
    class AttendanceRecord {
        +int StudentId
        +DateOnly Date
        +AttendanceStatus Status
    }
    class AttendanceSummary {
        +int PresentCount
        +int LateCount
        +int AbsentCount
        +int EarlyLeaveCount
        +int TotalCount
        +double Rate
    }
    class StudentService {
        -List~Student~ _students
        +Add(string name) Student
        +GetAll() List~Student~
        +FindById(int id) Student
        +Rename(int id, string newName) bool
        +Remove(int id) bool
    }
    class AttendanceService {
        -List~AttendanceRecord~ _records
        +CanCheckDate(DateOnly date) bool
        +Check(int studentId, DateOnly date, AttendanceStatus status) bool
        +GetByDate(DateOnly date) List~AttendanceRecord~
        +GetByStudent(int studentId) List~AttendanceRecord~
        +GetSummary(int studentId) AttendanceSummary
        +RemoveByStudent(int studentId) void
    }
    class AppData {
        +List~Student~ Students
        +List~AttendanceRecord~ Records
    }
    class JsonStorage {
        -string _filePath
        +string DefaultFilePath$
        +string FilePath
        +string BackupPath
        +Load() AppData
        +Save(AppData data) void
    }

    AttendanceRecord --> Student : StudentId로 참조
    AttendanceRecord --> AttendanceStatus
    StudentService --> Student : 관리
    AttendanceService --> AttendanceRecord : 관리
    AttendanceService ..> AttendanceSummary : 생성
    AppData --> Student : 포함
    AppData --> AttendanceRecord : 포함
    class DataFileLock {
        +TryAcquire(string dataFilePath)$ DataFileLock
        +Dispose() void
    }
    JsonStorage ..> AppData : 저장/불러오기
```

> 다이어그램에서는 nullable 표시(`?`)를 생략했다. 실제 타입은 2장의 표를 따른다. `$`는 static(객체 없이 클래스 이름으로 쓰는 것)이라는 뜻이다.

## 4. 데이터 저장 형식

### 4.1 결정 사항

| 항목 | 결정 | 이유 |
|---|---|---|
| 파일 이름 | `data.json` | `.gitignore`에도 등록해, 경로를 지정해 저장소 안에 만들더라도 실제 학생 정보가 올라가지 않음 |
| 저장 위치 | 사용자 데이터 폴더 `%LOCALAPPDATA%\AttendanceManager\data.json` (`JsonStorage.DefaultFilePath`) | 어느 폴더에서 실행하든 콘솔과 WinForms가 같은 파일을 쓰도록. 저장소 폴더 밖이라 실수로 커밋될 일도 없음 (v2.0에서 "실행한 폴더"에서 변경) |
| enum 저장 방식 | 문자열 (`"Present"`) | 파일을 열어도 읽기 쉽고, enum 순서가 바뀌어도 데이터가 틀어지지 않음 |
| 날짜 형식 | `"yyyy-MM-dd"` | 국제 표준(ISO 8601) 형식 |
| 한글 | 이스케이프 없이 그대로 저장 | 파일을 열어 내용을 바로 확인할 수 있도록 (NF-03) |
| 저장 시점 | 데이터를 바꾸는 작업이 끝난 직후 | 프로그램이 비정상 종료되어도 데이터 손실을 줄이기 위해 (NF-01) |
| 손상된 파일 | `data.json.bak`으로 백업하고 빈 데이터로 시작 | 기존 기록을 덮어써서 잃지 않도록. 백업 파일도 `.gitignore`에 등록 |
| 동시 실행 | 같은 파일을 쓰는 프로그램은 한 번에 하나만 실행 (`DataFileLock`) | 두 프로그램이 동시에 저장하면 나중에 저장한 쪽이 다른 쪽의 변경 내용을 덮어쓰기 때문 (NF-04) |

### 4.2 예시

`AppData` 클래스의 구조가 그대로 파일 구조가 된다.

```json
{
  "Students": [
    { "Id": 1, "Name": "김민준" },
    { "Id": 2, "Name": "이서연" }
  ],
  "Records": [
    { "StudentId": 1, "Date": "2026-12-08", "Status": "Present" },
    { "StudentId": 2, "Date": "2026-12-08", "Status": "Late" }
  ]
}
```

> 예시의 이름은 모두 가상의 이름이다.

## 5. 콘솔 화면 설계

### 5.1 메인 메뉴

| 번호 | 메뉴 | 기능 ID |
|---|---|---|
| 1 | 학생 등록 | F-01 |
| 2 | 학생 목록 | F-02 |
| 3 | 학생 이름 수정 | F-03 |
| 4 | 학생 삭제 | F-04 |
| 5 | 출석 체크 | F-05 |
| 6 | 날짜별 출석 조회 | F-06 |
| 7 | 학생별 출석 조회 | F-07 |
| 8 | 출석 통계 | F-08 |
| 0 | 종료 | |

- F-09(데이터 저장/불러오기)는 메뉴 없이 자동으로 동작한다.

```
===== 학생 출석 관리 =====
1. 학생 등록
2. 학생 목록
3. 학생 이름 수정
4. 학생 삭제
5. 출석 체크
6. 날짜별 출석 조회
7. 학생별 출석 조회
8. 출석 통계
0. 종료
선택 >
```

### 5.2 주요 화면

#### 학생 등록 (F-01)

```
[학생 등록]
이름: 김민준
1번 김민준 학생이 등록되었습니다.
```

```
[학생 등록]
이름:
이름이 비어 있어 등록하지 못했습니다.
```

#### 출석 체크 (F-05)

```
[출석 체크]
날짜 입력 (yyyy-MM-dd, 엔터 = 오늘):
2026-12-08 출석 체크  (1)출석 (2)지각 (3)결석 (4)조퇴
1번 김민준 > 1
2번 이서연 > 2
출석 체크가 완료되었습니다.
```

#### 날짜별 출석 조회 (F-06)

```
[날짜별 출석 조회]
날짜 입력 (yyyy-MM-dd, 엔터 = 오늘): 2026-12-08
2026-12-08 출석 현황
번호  이름      상태
1     김민준    출석
2     이서연    지각
```

```
[날짜별 출석 조회]
날짜 입력 (yyyy-MM-dd, 엔터 = 오늘): 2026-12-05
2026-12-05의 출석 기록이 없습니다.
```

#### 학생별 출석 조회 (F-07)

```
[학생별 출석 조회]
1번 김민준
2번 이서연
학생 번호 (취소: Enter): 1
1번 김민준 출석 기록
2026-12-08  출석
2026-12-09  지각
```

#### 출석 통계 (F-08)

```
[출석 통계]
번호  이름      출석  지각  결석  조퇴  출석률
1     김민준    9     1     0     0     100.0%
2     이서연    7     0     3     0     70.0%
3     박지호    0     0     0     0     기록 없음
```

### 5.3 주요 기능 흐름

#### 학생 삭제 (F-04, R-06)

1. 학생 목록을 보여주고 학생 번호를 입력받는다. 숫자가 아니면 다시 입력받고, Enter만 누르면 취소한다. (Program)
2. `StudentService.FindById(id)`로 학생을 찾는다. 없으면 "없는 번호입니다."를 출력하고 끝낸다. (완료 메시지에 이름을 쓰기 위해 먼저 찾는다)
3. `StudentService.Remove(id)`로 학생을 삭제하고, `AttendanceService.RemoveByStudent(id)`로 해당 학생의 출석 기록도 삭제한다. (R-06)
4. `JsonStorage.Save()`로 저장한다.
5. 완료 메시지를 출력한다.

#### 출석 체크 (F-05, R-03, R-05)

1. `StudentService.GetAll()`로 학생 목록을 가져온다. 학생이 없으면 "등록된 학생이 없습니다."를 출력하고 끝낸다.
2. 날짜를 입력받는다. 엔터만 누르면 오늘 날짜를 사용하고, 형식이 틀리면 다시 입력받는다. (Program)
3. `AttendanceService.CanCheckDate(date)`가 `false`면 "미래 날짜는 출석 체크할 수 없습니다."를 출력하고 날짜를 다시 입력받는다. (R-05)
4. 학생 목록을 번호순으로 돌면서 출석 상태 번호(1~4)를 입력받는다. 범위를 벗어나면 다시 입력받는다. (Program)
5. 학생마다 `AttendanceService.Check(studentId, date, status)`를 호출한다. 같은 날짜의 기록이 있으면 수정된다. (R-03)
6. 모든 학생의 입력이 끝나면 `JsonStorage.Save()`로 저장한다. 도중에 입력이 끝나 버려도, 그때까지 입력한 학생의 기록은 저장한다.
7. 완료 메시지를 출력한다.

## 6. WinForms 화면 설계

### 6.1 탭 구성

창 하나에 탭 4개를 둔다. 창 아래쪽의 안내 줄은 모든 탭이 함께 쓴다.

| 탭 | 화면 구성 | 기능 ID |
|---|---|---|
| 학생 관리 | 왼쪽: 학생 목록 표 (번호, 이름). 오른쪽: 이름 입력 칸, [등록] [이름 수정] [삭제] 버튼 | F-01 ~ F-04 |
| 출석 체크 | 위: 날짜 선택, [모두 출석] [저장] 버튼. 아래: 표 (번호, 이름, 상태 목록 상자) | F-05 |
| 출석 조회 | 왼쪽: 날짜별 조회 (날짜 선택 + 표: 번호, 이름, 상태). 오른쪽: 학생별 조회 (학생 선택 + 표: 날짜, 상태) | F-06, F-07 |
| 출석 통계 | 표 (번호, 이름, 출석, 지각, 결석, 조퇴, 출석률(%)). 머리글을 누르면 그 기준으로 정렬 | F-08 |

- 학생 목록에서 학생을 클릭하면 이름 칸에 그 이름이 들어간다. 이름 수정은 "클릭 → 이름 고치기 → [이름 수정]" 순서로 한다.
- 창 크기는 고정한다 (820 × 560). 컨트롤 위치를 단순하게 유지하기 위해서다.

### 6.2 주요 기능 흐름

#### 출석 체크 (F-05, R-03, R-04, R-05)

1. 날짜를 고른다. 기본값은 오늘이고, 미래 날짜는 고를 수 없다. (R-05)
2. 표에 전체 학생이 번호순으로 나온다. 그날 이미 체크한 학생은 상태가 미리 채워져 있다. (R-03)
3. 학생마다 상태를 고른다. [모두 출석]을 누르면 전체가 '출석'으로 채워지므로, 나머지 학생만 고치면 된다.
4. [저장]을 누르면 상태를 고른 학생만 `AttendanceService.Check()`를 호출한다. 비워 둔 학생은 건너뛴다. (R-04)
5. `JsonStorage.Save()`로 저장하고, 안내 줄에 "2026-12-09 3명의 출석을 저장했습니다."처럼 표시한다.

#### 학생 삭제 (F-04, R-06)

1. 목록에서 학생을 클릭하고 [삭제]를 누른다. 선택한 학생이 없으면 안내만 한다.
2. "이 학생의 출석 기록도 함께 삭제됩니다." 확인 창을 띄운다. 기본 버튼은 [아니요]로 해서, Enter를 잘못 눌러도 지워지지 않게 한다.
3. [예]를 누르면 콘솔과 같이 `StudentService.Remove()` → `AttendanceService.RemoveByStudent()` → `JsonStorage.Save()` 순서로 처리한다. (R-06)

## 7. 요구사항 반영 확인

| ID | 반영 위치 |
|---|---|
| F-01 | `StudentService.Add()` |
| F-02 | `StudentService.GetAll()` |
| F-03 | `StudentService.Rename()` |
| F-04 | `StudentService.Remove()`, `AttendanceService.RemoveByStudent()` (5.3, 6.2 학생 삭제 흐름) |
| F-05 | `AttendanceService.CanCheckDate()`, `AttendanceService.Check()` (5.3, 6.2 출석 체크 흐름) |
| F-06 | `AttendanceService.GetByDate()` |
| F-07 | `AttendanceService.GetByStudent()` |
| F-08 | `AttendanceService.GetSummary()`, `AttendanceSummary` |
| F-09 | `JsonStorage.Load()`, `JsonStorage.Save()` |
| R-01 | `StudentService.Add()`에서 현재 가장 큰 번호 + 1로 번호 부여 |
| R-02 | `StudentService.Add()`에서 이름 중복 검사를 하지 않음. 화면에서는 항상 번호와 이름을 함께 표시하고 번호로 선택 (WinForms 학생 선택 상자는 `1번 김민준` 모양) |
| R-03 | `AttendanceService.Check()`에서 같은 학생·같은 날짜 기록이 있으면 상태만 수정 |
| R-04 | `AttendanceService.GetSummary()`는 저장된 기록만 집계하며, 기록이 없는 날을 결석으로 만들지 않음 |
| R-05 | `AttendanceService.CanCheckDate()`, `AttendanceService.Check()`. WinForms는 날짜 선택 상자의 `MaxDate`로 미래 날짜를 고를 수 없게 함 (2.6) |
| R-06 | 학생 삭제 흐름에서 `AttendanceService.RemoveByStudent()` 호출 (5.3). WinForms는 삭제 전에 확인 창을 띄움 (6.2) |
| R-07 | `AttendanceService.GetSummary()`에서 계산, `AttendanceSummary.Rate`가 `null`이면 "기록 없음" 표시 (WinForms는 표 설정 `NullValue`, 2.6) |
| R-08 | `StudentService.Rename()`은 이름만 바꾸고 번호는 유지. 출석 기록은 `StudentId`로 연결되어 있어 그대로 유지됨 |
| R-09 | `AttendanceStatus` enum의 네 가지 값 |
| NF-01 | `JsonStorage`, 데이터를 바꾸는 작업 직후 저장 (4.1) |
| NF-02 | Program.cs의 입력 도우미 함수(`ReadNumber`, `ReadDate`, `ReadStatus`)의 형식 검사와 재입력 (2.5), WinForms는 잘못 입력할 수 없는 컨트롤 사용 (2.6), `JsonStorage.Load()`의 깨진 파일 백업 처리 (2.4) |
| NF-03 | JSON에 한글을 그대로 저장 (4.1), 콘솔 출력 인코딩 UTF-8 설정 (2.5). WinForms는 기본적으로 한글을 표시할 수 있음 |
| NF-04 | 두 화면 프로젝트가 같은 `AttendanceManager.Core`를 참조하고 (1.2), 같은 저장 위치 `JsonStorage.DefaultFilePath`를 사용 (4.1). `DataFileLock`으로 동시 실행을 막음 (2.4) |
