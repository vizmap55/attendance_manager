# 설계 문서

관련 문서: [요구사항 정의서](requirements.md)

## 1. 전체 구조

프로그램을 프로젝트 세 개로 나눴다.

| 프로젝트 | 하는 일 |
|---|---|
| `AttendanceManager.Core` | 공통 부분. 데이터 모양(Models), 업무 규칙(Services), 파일 저장(Data) |
| `AttendanceManager` | 콘솔 화면 |
| `AttendanceManager.WinForms` | Windows 창 화면 |

```mermaid
flowchart TD
    subgraph Core["AttendanceManager.Core (공통 라이브러리)"]
        S["Services<br/>업무 규칙"]
        D["Data<br/>파일 저장"]
        M["Models<br/>데이터의 모양"]
    end
    C["콘솔 화면"] --> S
    W["창 화면 (WinForms)"] --> S
    C --> D
    W --> D
    S --> M
    D --> M
```

화살표는 "사용한다"는 뜻이다.

**핵심 원칙: Core는 화면(`Console`, 창)을 쓰지 않는다.**
Core는 결과(`bool`, `null`)만 돌려주고, 안내 메시지는 화면이 보여 준다. 그래서 창 화면을 추가할 때 업무 규칙 코드를 고치지 않고 그대로 다시 쓸 수 있었다.

## 2. 클래스

### 2.1 Models (데이터의 모양)

| 클래스 | 속성 | 설명 |
|---|---|---|
| `Student` | `int Id`, `string Name` | 학생 한 명 |
| `AttendanceRecord` | `int StudentId`, `DateOnly Date`, `AttendanceStatus Status` | 출석 기록 한 건 |
| `AttendanceStatus` | `Present`, `Late`, `Absent`, `EarlyLeave` | 출석 상태 (enum, R-09) |
| `AttendanceSummary` | 상태별 횟수, `int TotalCount`, `double? Rate` | 한 학생의 통계 결과 |

- 출석 기록에는 학생 객체 대신 **학생 번호(`StudentId`)만** 저장한다. 이름을 바꿔도 학생 정보 한 곳만 고치면 된다. (R-08)
- 날짜는 `DateTime` 대신 **`DateOnly`**를 쓴다. 출석에는 시간이 필요 없다.
- 출석률 `Rate`는 **`double?`**이다. 기록이 없으면 `null`이 되어 "출석률 0%"와 구분할 수 있다. (R-07)

### 2.2 Services (업무 규칙)

| 클래스 | 메서드 | 하는 일 | 관련 |
|---|---|---|---|
| `StudentService` | `Add` | 학생 등록. 빈 이름이면 `null` | F-01, R-01 |
| | `GetAll` | 번호순 학생 목록 | F-02 |
| | `FindById` | 번호로 학생 찾기. 없으면 `null` | |
| | `Rename` | 이름 수정. 번호는 그대로 | F-03, R-08 |
| | `Remove` | 학생 삭제 | F-04 |
| `AttendanceService` | `CanCheckDate` | 출석 체크할 수 있는 날짜인지 확인 | R-05 |
| | `Check` | 출석 체크. 같은 날 기록이 있으면 수정 | F-05, R-03 |
| | `GetByDate` | 날짜별 기록 | F-06 |
| | `GetByStudent` | 학생별 기록 (날짜순) | F-07 |
| | `GetSummary` | 통계 계산 | F-08, R-04, R-07 |
| | `RemoveByStudent` | 한 학생의 기록 모두 삭제 | R-06 |

### 2.3 Data (파일 저장)

| 클래스 | 하는 일 |
|---|---|
| `AppData` | 파일에 저장할 데이터 묶음 (학생 목록 + 출석 기록 목록) |
| `JsonStorage` | `data.json` 저장(`Save`)과 불러오기(`Load`). 파일이 깨져 있으면 `data.json.bak`으로 백업한 뒤 빈 데이터로 시작한다. |
| `DataFileLock` | 같은 데이터 파일을 쓰는 프로그램이 동시에 두 개 켜지지 않게 막는다. 둘이 동시에 켜져 있으면 나중에 저장한 쪽이 다른 쪽의 변경 내용을 덮어쓰기 때문이다. (NF-04) |

## 3. 데이터 저장

- **위치:** `%LOCALAPPDATA%\AttendanceManager\data.json`. 콘솔과 창 화면이 같은 파일을 쓴다. 저장소 폴더 밖이라 GitHub에 올라가지 않는다.
- **저장 시점:** 데이터가 바뀔 때마다 바로 저장한다. (NF-01)
- **형식:** JSON. 출석 상태는 글자(`"Present"`)로, 날짜는 `yyyy-MM-dd`로, 한글은 그대로 저장한다.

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

## 4. 화면 설계

### 4.1 콘솔 화면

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

메뉴 1~8은 F-01~F-08에 해당한다. 저장과 불러오기(F-09)는 메뉴 없이 자동으로 한다.

```
[출석 체크]
날짜 입력 (yyyy-MM-dd, 엔터 = 오늘):
2026-12-08 출석 체크  (1)출석 (2)지각 (3)결석 (4)조퇴
1번 김민준 > 1
2번 이서연 > 2
출석 체크가 완료되었습니다.
```

- 숫자나 날짜를 잘못 입력하면 안내하고 다시 묻는다. (NF-02)
- 학생을 고를 때 Enter만 누르면 취소된다.

### 4.2 창 화면 (WinForms)

창 하나에 탭 4개를 둔다.

| 탭 | 구성 | 기능 |
|---|---|---|
| 학생 관리 | 학생 목록 표, 이름 입력 칸, [등록] [이름 수정] [삭제] 버튼 | F-01 ~ F-04 |
| 출석 체크 | 날짜 선택, 학생별 상태를 고르는 표, [모두 출석] [저장] 버튼 | F-05 |
| 출석 조회 | 날짜별 조회, 학생별 조회 | F-06, F-07 |
| 출석 통계 | 학생별 통계 표. 머리글을 누르면 정렬된다 | F-08 |

- 콘솔은 위에서 아래로 차례대로 실행되지만, 창 화면은 **이벤트 방식**이다. 버튼을 누르면 연결된 함수(`btnAdd_Click` 등)가 실행된다.
- 잘못 입력할 수 없게 만든다. 날짜는 달력에서 고르고, 미래 날짜는 고를 수 없다(R-05). 출석 상태는 목록에서 고른다.
- 학생을 삭제하기 전에 확인 창을 띄운다. 출석 기록도 함께 지워지기 때문이다. (R-06)
- 결과 안내는 창 아래쪽 안내 줄에 보여 준다.
