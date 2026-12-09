# 📋 Attendance Manager

> C#으로 만든 콘솔 기반 학생 출석 관리 프로그램

## 프로젝트 소개

담임 선생님이 반 학생들의 출석을 관리하는 콘솔 프로그램입니다.
학생 등록, 날짜별 출석 체크, 출석 조회와 출석률 통계 기능을 제공하며, 데이터는 JSON 파일로 저장되어 프로그램을 다시 실행해도 유지됩니다.

C#으로 배운 내용을 실제 프로젝트에 적용해 보기 위해 **요구사항 정의 → 설계 → 구현** 순서로 단계적으로 진행한 개인 프로젝트입니다.

## 주요 기능

- [x] 학생 등록 / 조회 / 삭제
- [x] 학생 이름 수정
- [x] 날짜별 출석 체크 (출석 · 지각 · 결석 · 조퇴)
- [x] 날짜별 / 학생별 출석 조회
- [x] 학생별 출석률 통계
- [x] JSON 파일 저장 / 불러오기

## 기술 스택

- C# / .NET 10 (LTS)
- System.Text.Json

## 문서

- [요구사항 정의서](docs/requirements.md)
- [설계 문서](docs/design.md)

## 실행 방법

### 요구 환경

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

### 실행

```bash
git clone https://github.com/vizmap55/attendance_manager.git
cd attendance_manager
dotnet run --project src/AttendanceManager
```

## 실행 화면

(개발 후 작성 예정)

## 개발 기록

(트러블슈팅, 배운 점을 개발하면서 기록)
