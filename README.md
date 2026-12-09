# 📋 Attendance Manager

> C#으로 만든 학생 출석 관리 프로그램 (콘솔 + Windows Forms)

## 프로젝트 소개

담임 선생님이 반 학생들의 출석을 관리하는 프로그램입니다.
학생 등록, 날짜별 출석 체크, 출석 조회와 출석률 통계 기능을 제공하며, 데이터는 JSON 파일로 저장되어 프로그램을 다시 실행해도 유지됩니다.

**콘솔 화면**과 **Windows 창 화면(WinForms)** 두 가지로 쓸 수 있고, 두 화면은 같은 업무 규칙 코드와 같은 데이터 파일을 함께 사용합니다.

C#으로 배운 내용을 실제 프로젝트에 적용해 보기 위해 **요구사항 정의 → 설계 → 구현** 순서로 단계적으로 진행한 개인 프로젝트입니다. 콘솔 버전(v1)을 먼저 완성한 뒤, 같은 코드 위에 WinForms 화면(v2)을 추가했습니다.

## 주요 기능

- [x] 학생 등록 / 조회 / 삭제
- [x] 학생 이름 수정
- [x] 날짜별 출석 체크 (출석 · 지각 · 결석 · 조퇴)
- [x] 날짜별 / 학생별 출석 조회
- [x] 학생별 출석률 통계
- [x] JSON 파일 저장 / 불러오기
- [x] Windows 창 화면 (WinForms, v2.0)

## 기술 스택

- C# / .NET 10 (LTS)
- Windows Forms (v2.0)
- System.Text.Json

## 문서

- [요구사항 정의서](docs/requirements.md)
- [설계 문서](docs/design.md)

## 실행 방법

### 요구 환경

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Windows 창 버전: Windows + Visual Studio 2026 (워크로드: **.NET 데스크톱 개발**)

### 내려받기

```bash
git clone https://github.com/vizmap55/attendance_manager.git
cd attendance_manager
```

### Windows 창 버전 (Visual Studio)

1. `AttendanceManager.slnx`를 Visual Studio로 엽니다.
2. 솔루션 탐색기에서 `AttendanceManager.WinForms`를 마우스 오른쪽 버튼으로 클릭 → **시작 프로젝트로 설정**
3. **F5** (디버깅 시작)

명령줄에서는 `dotnet run --project src/AttendanceManager.WinForms`로도 실행할 수 있습니다.

### 콘솔 버전

```bash
dotnet run --project src/AttendanceManager
```

### 데이터 저장 위치

두 버전이 같은 파일을 씁니다. 콘솔에서 등록한 학생이 창 화면에도 보입니다.

- `%LOCALAPPDATA%\AttendanceManager\data.json` (예: `C:\Users\사용자이름\AppData\Local\AttendanceManager\data.json`)
- 콘솔 버전은 실행할 때 경로를 주면 그 파일을 씁니다. 실제 데이터를 건드리지 않고 시험해 볼 때 사용합니다.
  ```bash
  dotnet run --project src/AttendanceManager -- test/data.json
  ```
- 저장소 폴더 밖에 저장되므로 실제 학생 정보가 GitHub에 올라가지 않습니다. 저장소 안에 만들더라도 `data.json`은 `.gitignore`에 등록되어 있습니다.

## 실행 화면

> 아래 이름은 모두 가상의 이름입니다.

### Windows 창 (WinForms)

탭 4개(학생 관리, 출석 체크, 출석 조회, 출석 통계)로 모든 기능을 마우스로 사용할 수 있습니다. 출석 체크는 날짜를 고르고 [모두 출석]을 누른 뒤 지각·결석한 학생만 고치면 됩니다.

<!-- 스크린샷을 docs/images 폴더에 저장한 뒤, 이 줄과 사진 세 줄 아래의 닫는 줄을 지우면 사진이 나타납니다.
![학생 관리](docs/images/winforms-students.png)
![출석 체크](docs/images/winforms-check.png)
![출석 통계](docs/images/winforms-stats.png)
-->

### 콘솔

**메인 메뉴**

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

**출석 체크**

```
선택 > 5
[출석 체크]
날짜 입력 (yyyy-MM-dd, 엔터 = 오늘): 2099-01-01
미래 날짜는 출석 체크할 수 없습니다.
날짜 입력 (yyyy-MM-dd, 엔터 = 오늘): 2026-12-08
2026-12-08 출석 체크  (1)출석 (2)지각 (3)결석 (4)조퇴
1번 김민준 > 1
2번 이서연 > 2
3번 박지호 > 5
1~4 중에서 입력해 주세요.
3번 박지호 > 3
출석 체크가 완료되었습니다.
```

**날짜별 출석 조회**

```
선택 > 6
[날짜별 출석 조회]
날짜 입력 (yyyy-MM-dd, 엔터 = 오늘): 2026-12-08
2026-12-08 출석 현황
번호  이름      상태
1     김민준    출석
2     이서연    지각
3     박지호    결석
```

**출석 통계**

```
선택 > 8
[출석 통계]
번호  이름      출석  지각  결석  조퇴  출석률
1     김민준    2     1     0     1     100.0%
2     이서연    2     1     1     0     75.0%
3     박지호    0     0     4     0     0.0%
4     최하은    0     0     0     0     기록 없음
```

## 프로젝트 구조

```
attendance_manager/
├─ AttendanceManager.slnx
├─ docs/
│  ├─ requirements.md                요구사항 정의서
│  └─ design.md                      설계 문서
└─ src/
   ├─ AttendanceManager.Core/        공통 라이브러리 (두 화면이 함께 사용)
   │  ├─ Models/                     데이터의 모양
   │  │  ├─ AttendanceStatus.cs
   │  │  ├─ Student.cs
   │  │  ├─ AttendanceRecord.cs
   │  │  └─ AttendanceSummary.cs
   │  ├─ Services/                   업무 규칙
   │  │  ├─ StudentService.cs
   │  │  └─ AttendanceService.cs
   │  └─ Data/                       파일 저장
   │     ├─ AppData.cs
   │     └─ JsonStorage.cs
   ├─ AttendanceManager/             콘솔 화면
   │  └─ Program.cs                  메뉴, 입력, 출력
   └─ AttendanceManager.WinForms/    Windows 창 화면
      ├─ Program.cs                  프로그램 시작
      ├─ MainForm.cs                 버튼을 눌렀을 때 하는 일
      └─ MainForm.Designer.cs        화면 배치 (Visual Studio 디자이너가 관리)
```

화면(콘솔, WinForms)과 업무 규칙·저장(Core)을 다른 프로젝트로 나누고, **Core에서는 `Console`도 창도 쓰지 않도록** 했습니다. 그래서 두 화면이 같은 Core를 함께 쓸 수 있고, WinForms 화면을 추가할 때 Models와 Services 코드는 한 줄도 고치지 않았습니다. 자세한 내용은 [설계 문서](docs/design.md)에 있습니다.

## 개발 기록

### 트러블슈팅

**1. 표에서 한글 이름이 들어간 칸이 어긋남**
- 문제: 콘솔 표는 보통 `{name,-10}`처럼 글자 수로 칸을 맞추는데, 이렇게 하면 한글 이름이 있는 줄만 오른쪽으로 밀립니다.
- 원인: 콘솔에서 한글은 영어·숫자보다 2배 넓게(2칸) 보이는데, 글자 수는 1개로 셉니다.
- 해결: 한글 한 글자를 2칸으로 세어 공백을 채우는 `PadDisplay` 함수를 만들었습니다.

**2. 입력이 끝나면 메뉴가 끝없이 반복됨**
- 문제: 입력이 끝나 버리면(`Ctrl + Z` 등) 메뉴가 끝없이 출력될 수 있었습니다.
- 원인: `Console.ReadLine()`은 입력이 끝나면 `null`을 돌려주고, 그 뒤로도 계속 `null`만 돌려줍니다.
- 해결: 메뉴와 모든 입력 함수에서 `null`을 종료 또는 취소로 처리했습니다.

**3. 저장 파일이 깨져 있으면 기존 기록을 잃을 수 있음**
- 문제: 처음 설계는 "깨진 파일이면 빈 데이터로 시작"이었는데, 그 상태로 저장하면 기존 파일을 덮어써서 기록을 되살릴 수 없었습니다.
- 해결: 덮어쓰기 전에 `data.json.bak`으로 백업하고, 백업 사실을 화면에 알리도록 바꿨습니다. 백업 파일도 `.gitignore`에 추가했습니다.

**4. 빌드는 성공했지만 설계와 다른 코드**
- 문제: enum 이름을 프로젝트 이름으로 잘못 쓰거나, `double?`의 `?`를 빠뜨려도 빌드는 성공했습니다.
- 배운 점: 컴파일러는 문법만 검사합니다. 코드를 쓴 뒤 설계 문서의 표와 한 줄씩 비교하는 검사를 따로 했습니다.

**5. 콘솔과 창 화면이 서로 다른 데이터를 볼 수 있음**
- 문제: 처음에는 "프로그램을 실행한 폴더"에 `data.json`을 저장했습니다. 그런데 Visual Studio는 `bin\Debug\...` 폴더에서 프로그램을 실행하기 때문에, 콘솔과 창 화면이 각자 다른 `data.json`을 만들 수 있었습니다.
- 원인: `"data.json"` 같은 상대 경로는 "지금 있는 폴더"를 기준으로 하기 때문에, 실행 방법에 따라 위치가 바뀝니다.
- 해결: 저장 위치를 사용자 데이터 폴더(`%LOCALAPPDATA%\AttendanceManager`)로 고정하는 `JsonStorage.DefaultFilePath`를 만들어 두 화면이 함께 쓰게 했습니다.

**6. 창이 뜨자마자 첫 번째 학생 이름이 입력 칸에 들어감**
- 문제: 학생 목록에서 고른 학생의 이름을 입력 칸에 넣는 기능을 "선택이 바뀔 때(`SelectionChanged`)" 실행되게 했더니, 창이 뜨자마자 첫 번째 학생 이름이 입력 칸에 들어가 있었습니다. 새 학생을 등록하려면 그 이름부터 지워야 했습니다.
- 원인: 표(`DataGridView`)는 창에 나타날 때 첫 줄을 저절로 선택합니다. 사람이 고르지 않아도 "선택이 바뀜" 이벤트가 일어납니다.
- 해결: 사람이 직접 클릭했을 때만 실행되는 `CellClick` 이벤트로 바꾸고, 창이 뜰 때 저절로 된 선택은 지웠습니다.

### 배운 점

- **설계 먼저:** 요구사항과 규칙(R-01 ~ R-09)을 먼저 정해 두니, 구현할 때 "이럴 땐 어떻게 하지?"를 고민하지 않고 규칙대로 만들 수 있었습니다.
- **null 다루기:** `?`를 붙여 "비어 있을 수 있음"을 타입으로 표현했습니다. 예를 들어 출석률을 `double?`로 두어 "기록 없음"과 "0%"를 구분했습니다.
- **LINQ:** `Where`, `OrderBy`, `Count`, `Max`, `FirstOrDefault`로 목록을 검색하고 집계했습니다.
- **Git 습관:** 커밋 전에 `git status`로 들어갈 파일을 확인하고, 기능 단위로 커밋했습니다.
- **화면과 규칙 분리의 효과:** 처음부터 Services와 Data에서 `Console`을 쓰지 않았기 때문에, WinForms 화면을 추가할 때 업무 규칙 코드를 다시 쓰지 않고 그대로 가져다 쓸 수 있었습니다.
- **이벤트 방식:** 콘솔은 위에서 아래로 차례대로 실행되지만, WinForms는 버튼 클릭 같은 일(이벤트)이 생길 때 연결된 함수가 실행됩니다.

### 향후 계획

[요구사항 정의서의 향후 확장 계획](docs/requirements.md#7-향후-확장-계획)을 참고해 주세요. (SQLite, xUnit 단위 테스트, CSV 내보내기 등)
