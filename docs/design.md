# 설계 문서

> 문서 버전: v1.1 (2026-12-09) — 구현 결과 반영 (손상된 저장 파일 백업, 입력 도우미 함수, 학생별 조회 화면)
> 관련 문서: [요구사항 정의서](requirements.md)

## 1. 전체 구조

### 1.1 계층 구조

프로그램을 화면(Program), 업무 규칙(Services), 저장(Data), 데이터 모양(Models)으로 나눈다. 화살표는 "사용한다"는 뜻이다.

```mermaid
flowchart TD
    P["Program.cs<br/>화면: 메뉴, 입력, 출력"] --> S["Services<br/>업무 규칙"]
    P --> D["Data<br/>파일 저장"]
    P --> M["Models<br/>데이터의 모양"]
    S --> M
    D --> M
```

### 1.2 폴더 구조

```
src/AttendanceManager/
├─ Program.cs        화면 (메뉴, 입력, 출력)
├─ Models/           데이터의 모양 (학생, 출석 기록, 통계 결과)
├─ Services/         업무 규칙 (등록, 출석 체크, 통계)
└─ Data/             파일 저장과 불러오기
```

### 1.3 역할 분담 원칙

| 검사 종류 | 담당 | 예시 |
|---|---|---|
| 입력 형식 검사 | Program.cs | 숫자 칸에 문자 입력, 날짜 형식 오류 |
| 업무 규칙 검사 | Services | 빈 이름 (F-01), 미래 날짜 (R-05), 하루 한 기록 (R-03) |

> **Services와 Data는 `Console`을 사용하지 않는다. 화면 입출력은 Program.cs만 담당한다.**
>
> 이렇게 하면 화면을 콘솔에서 WinForms 등으로 바꿀 때 Program.cs만 새로 만들면 되고, Services와 Data는 그대로 재사용할 수 있다.

## 2. 클래스 설계

### 2.1 클래스 목록

| 클래스 | 폴더 | 역할 |
|---|---|---|
| `AttendanceStatus` | Models | 출석 상태 enum (출석, 지각, 결석, 조퇴) |
| `Student` | Models | 학생 한 명 |
| `AttendanceRecord` | Models | 출석 기록 한 건 |
| `AttendanceSummary` | Models | 학생 한 명의 출석 통계 결과 |
| `StudentService` | Services | 학생 등록, 조회, 이름 수정, 삭제 |
| `AttendanceService` | Services | 출석 체크, 조회, 통계 |
| `AppData` | Data | 파일에 저장할 데이터 묶음 |
| `JsonStorage` | Data | `data.json` 저장과 불러오기 |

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
- 안내 메시지 출력은 결과를 받은 Program.cs가 담당한다. (1.3 역할 분담 원칙)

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
| `Load()` | `AppData` | 파일에서 불러오기. 파일이 없으면 빈 `AppData` 반환. 내용이 깨졌으면 `data.json.bak`으로 백업한 뒤 빈 `AppData` 반환 | F-09, NF-01, NF-02 |
| `Save(AppData data)` | `void` | 파일에 저장 | F-09, NF-01 |

| 속성 | 타입 | 설명 |
|---|---|---|
| `BackupPath` | `string?` | 마지막 `Load()`에서 깨진 파일을 백업했다면 그 경로. 문제가 없으면 `null` |

**설계 이유**
- 깨진 파일을 그냥 빈 데이터로 덮어쓰면 기존 기록을 되살릴 방법이 없다. 그래서 덮어쓰기 전에 백업해 둔다.
- Data는 `Console`을 쓰지 않으므로(1.3), 백업 사실은 `BackupPath`로 알려주고 안내 메시지는 Program.cs가 출력한다.

### 2.5 Program.cs

- 시작할 때 `JsonStorage.Load()`로 데이터를 불러와 `AppData.Students`는 `StudentService`에, `AppData.Records`는 `AttendanceService`에 넘긴다.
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
    JsonStorage ..> AppData : 저장/불러오기
```

> 다이어그램에서는 nullable 표시(`?`)를 생략했다. 실제 타입은 2장의 표를 따른다.

## 4. 데이터 저장 형식

### 4.1 결정 사항

| 항목 | 결정 | 이유 |
|---|---|---|
| 파일 이름 | `data.json` | `.gitignore`에 등록되어 실제 학생 정보가 저장소에 올라가지 않음 |
| 저장 위치 | 프로그램을 실행한 폴더 | 설정 없이 단순하게 사용하기 위해 |
| enum 저장 방식 | 문자열 (`"Present"`) | 파일을 열어도 읽기 쉽고, enum 순서가 바뀌어도 데이터가 틀어지지 않음 |
| 날짜 형식 | `"yyyy-MM-dd"` | 국제 표준(ISO 8601) 형식 |
| 한글 | 이스케이프 없이 그대로 저장 | 파일을 열어 내용을 바로 확인할 수 있도록 (NF-03) |
| 저장 시점 | 데이터를 바꾸는 작업이 끝난 직후 | 프로그램이 비정상 종료되어도 데이터 손실을 줄이기 위해 (NF-01) |
| 손상된 파일 | `data.json.bak`으로 백업하고 빈 데이터로 시작 | 기존 기록을 덮어써서 잃지 않도록. 백업 파일도 `.gitignore`에 등록 |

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

## 5. 메뉴 및 화면 설계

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

## 6. 요구사항 반영 확인

| ID | 반영 위치 |
|---|---|
| F-01 | `StudentService.Add()` |
| F-02 | `StudentService.GetAll()` |
| F-03 | `StudentService.Rename()` |
| F-04 | `StudentService.Remove()`, `AttendanceService.RemoveByStudent()` (5.3 학생 삭제 흐름) |
| F-05 | `AttendanceService.CanCheckDate()`, `AttendanceService.Check()` (5.3 출석 체크 흐름) |
| F-06 | `AttendanceService.GetByDate()` |
| F-07 | `AttendanceService.GetByStudent()` |
| F-08 | `AttendanceService.GetSummary()`, `AttendanceSummary` |
| F-09 | `JsonStorage.Load()`, `JsonStorage.Save()` |
| R-01 | `StudentService.Add()`에서 현재 가장 큰 번호 + 1로 번호 부여 |
| R-02 | `StudentService.Add()`에서 이름 중복 검사를 하지 않음. 화면에서는 항상 번호와 이름을 함께 표시하고 번호로 선택 |
| R-03 | `AttendanceService.Check()`에서 같은 학생·같은 날짜 기록이 있으면 상태만 수정 |
| R-04 | `AttendanceService.GetSummary()`는 저장된 기록만 집계하며, 기록이 없는 날을 결석으로 만들지 않음 |
| R-05 | `AttendanceService.CanCheckDate()`, `AttendanceService.Check()` |
| R-06 | 학생 삭제 흐름에서 `AttendanceService.RemoveByStudent()` 호출 (5.3) |
| R-07 | `AttendanceService.GetSummary()`에서 계산, `AttendanceSummary.Rate`가 `null`이면 "기록 없음" 표시 |
| R-08 | `StudentService.Rename()`은 이름만 바꾸고 번호는 유지. 출석 기록은 `StudentId`로 연결되어 있어 그대로 유지됨 |
| R-09 | `AttendanceStatus` enum의 네 가지 값 |
| NF-01 | `JsonStorage`, 데이터를 바꾸는 작업 직후 저장 (4.1) |
| NF-02 | Program.cs의 입력 도우미 함수(`ReadNumber`, `ReadDate`, `ReadStatus`)의 형식 검사와 재입력 (2.5), `JsonStorage.Load()`의 깨진 파일 백업 처리 (2.4) |
| NF-03 | JSON에 한글을 그대로 저장 (4.1), 콘솔 출력 인코딩 UTF-8 설정 (2.5) |
