# 📋 Attendance Manager

C#으로 만든 학생 출석 관리 프로그램입니다.
**콘솔 화면**과 **Windows 창 화면(WinForms)** 두 가지로 쓸 수 있습니다.

## 주요 기능

- 학생 등록, 목록, 이름 수정, 삭제
- 날짜별 출석 체크 (출석 · 지각 · 결석 · 조퇴)
- 날짜별 / 학생별 출석 조회
- 학생별 출석률 통계
- JSON 파일 저장 / 불러오기

## 기술 스택

C# / .NET 10, Windows Forms, System.Text.Json

## 실행 방법

**Windows 창 버전** (Visual Studio 2026, 워크로드: .NET 데스크톱 개발)

1. `AttendanceManager.slnx`를 Visual Studio로 엽니다.
2. `AttendanceManager.WinForms`를 마우스 오른쪽 버튼으로 클릭 → **시작 프로젝트로 설정**
3. **F5**를 누릅니다.

**콘솔 버전** (.NET 10 SDK)

```bash
dotnet run --project src/AttendanceManager
```

- 데이터는 `%LOCALAPPDATA%\AttendanceManager\data.json`에 저장되며, 두 버전이 같은 파일을 씁니다.
- 서로의 변경 내용을 덮어쓰지 않도록 두 버전을 동시에 실행할 수는 없습니다.

## 실행 화면

> 이름은 모두 가상의 이름입니다.

<!-- 스크린샷을 docs/images 폴더에 저장한 뒤, 이 줄과 사진 세 줄 아래의 닫는 줄을 지우면 사진이 나타납니다.
![학생 관리](docs/images/winforms-students.png)
![출석 체크](docs/images/winforms-check.png)
![출석 통계](docs/images/winforms-stats.png)
-->

**콘솔 - 출석 통계**

```
[출석 통계]
번호  이름      출석  지각  결석  조퇴  출석률
1     김민준    2     1     0     1     100.0%
2     이서연    2     1     1     0     75.0%
3     박지호    0     0     4     0     0.0%
4     최하은    0     0     0     0     기록 없음
```

## 프로젝트 구조

```
src/
├─ AttendanceManager.Core/       공통 부분 (두 화면이 함께 사용)
│  ├─ Models/                    데이터의 모양 (학생, 출석 기록)
│  ├─ Services/                  업무 규칙 (등록, 출석 체크, 통계)
│  └─ Data/                      파일 저장
├─ AttendanceManager/            콘솔 화면
└─ AttendanceManager.WinForms/   Windows 창 화면
docs/
├─ requirements.md               요구사항 정의서
└─ design.md                     설계 문서
```

화면과 업무 규칙을 다른 프로젝트로 나눠서, 창 화면을 추가할 때 업무 규칙 코드를 고치지 않고 그대로 다시 썼습니다.

- [요구사항 정의서](docs/requirements.md)
- [설계 문서](docs/design.md)

## 트러블슈팅

| 문제 | 해결 |
|---|---|
| 콘솔 표에서 한글 이름이 있는 줄만 칸이 밀림 | 한글은 화면에서 2칸을 차지하므로, 2칸으로 세어 칸을 맞추는 `PadDisplay` 함수를 만듦 |
| 저장 파일이 깨져 있으면 빈 데이터로 덮어써서 기록을 잃음 | 덮어쓰기 전에 `data.json.bak`으로 백업 |
| 실행 방법에 따라 콘솔과 창 화면이 서로 다른 `data.json`을 씀 | 저장 위치를 사용자 데이터 폴더로 고정 |
| 두 프로그램을 동시에 켜면 나중에 저장한 쪽이 다른 쪽의 변경 내용을 덮어씀 | 잠금(`Mutex`)을 이용해 한 번에 하나만 실행되게 함 |
| 출석률로 정렬하면 `100.0%`가 `33.3%`보다 앞에 옴 | 출석률을 글자 대신 숫자로 넣어 정렬 |
| 창이 뜨자마자 첫 번째 학생 이름이 입력 칸에 들어감 | 사람이 클릭했을 때만 실행되는 `CellClick` 이벤트로 바꿈 |

## 향후 계획

- SQLite 데이터베이스 적용
- xUnit 단위 테스트 추가
- CSV 파일 내보내기
