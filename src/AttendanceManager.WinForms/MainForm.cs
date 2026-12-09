using System.ComponentModel;
using AttendanceManager.Data;
using AttendanceManager.Models;
using AttendanceManager.Services;

namespace AttendanceManager.WinForms;

// 학생 출석 관리 화면 (v2.0)
// 화면 배치는 MainForm.Designer.cs에, 버튼을 눌렀을 때 하는 일은 이 파일에 있다.
// 콘솔 버전과 같은 Core(Services, Data)를 쓰고, 이 파일은 "화면"만 담당한다.
public partial class MainForm : Form
{
    private readonly JsonStorage _storage;
    private readonly AppData _data;
    private readonly StudentService _studentService;
    private readonly AttendanceService _attendanceService;

    public MainForm(string dataFilePath)
    {
        InitializeComponent();

        // 시작할 때 파일에서 데이터를 불러와 두 Service에 넘긴다 (F-09)
        _storage = new JsonStorage(dataFilePath);
        _data = _storage.Load();
        _studentService = new StudentService(_data.Students);
        _attendanceService = new AttendanceService(_data.Records);

        // 미래 날짜는 아예 고를 수 없게 막는다 (R-05)
        dtpCheckDate.MaxDate = DateTime.Today;
        dtpLookupDate.MaxDate = DateTime.Today;
        dtpCheckDate.Value = DateTime.Today;
        dtpLookupDate.Value = DateTime.Today;

        RefreshStudentViews();
        LoadByDateGrid();
        LoadStatsGrid();

        if (_storage.BackupPath != null)
        {
            ShowMessage($"저장 파일이 손상되어 빈 데이터로 시작합니다. 기존 파일: {_storage.BackupPath}");
        }
        else
        {
            ShowMessage($"데이터 파일: {Path.GetFullPath(_storage.FilePath)}");
        }
    }

    // 창이 처음 화면에 나타난 뒤에 실행된다
    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);

        // 창이 뜰 때 표가 첫 줄을 저절로 선택하는데, 처음에는 아무도 선택하지 않은 상태로 둔다
        dgvStudents.ClearSelection();

        if (_storage.BackupPath != null)
        {
            MessageBox.Show(this,
                $"저장 파일이 손상되어 빈 데이터로 시작합니다.\n기존 파일은 아래 위치에 보관했습니다.\n\n{_storage.BackupPath}",
                "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    // 탭을 바꿀 때마다 조회/통계를 최신 데이터로 다시 그린다
    private void tabMain_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (tabMain.SelectedTab == tabLookup)
        {
            LoadByDateGrid();
            LoadByStudentGrid();
        }
        else if (tabMain.SelectedTab == tabStats)
        {
            LoadStatsGrid();
        }
    }

    // ===== 학생 관리 탭 (F-01 ~ F-04) =====

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        // 입력 형식 검사는 화면이 한다
        if (string.IsNullOrWhiteSpace(txtName.Text))
        {
            ShowMessage("이름을 입력해 주세요.");
            txtName.Focus();
            return;
        }

        Student? student = _studentService.Add(txtName.Text);
        if (student == null)
        {
            ShowMessage("이름이 비어 있어 등록하지 못했습니다.");
            return;
        }

        RefreshStudentViews();
        if (SaveData())
        {
            ShowMessage($"{student.Id}번 {student.Name} 학생이 등록되었습니다.");
        }
        txtName.Focus();
    }

    private void btnRename_Click(object? sender, EventArgs e)
    {
        Student? student = GetSelectedStudent();
        if (student == null)
        {
            ShowMessage("이름을 바꿀 학생을 목록에서 먼저 선택해 주세요.");
            return;
        }

        if (string.IsNullOrWhiteSpace(txtName.Text))
        {
            ShowMessage("새 이름을 입력해 주세요.");
            txtName.Focus();
            return;
        }

        string oldName = student.Name;
        if (!_studentService.Rename(student.Id, txtName.Text))
        {
            ShowMessage("이름이 비어 있어 수정하지 못했습니다.");
            return;
        }

        RefreshStudentViews();
        if (SaveData())
        {
            ShowMessage($"{student.Id}번 학생의 이름을 '{oldName}'에서 '{student.Name}'(으)로 수정했습니다.");
        }
    }

    private void btnRemove_Click(object? sender, EventArgs e)
    {
        Student? student = GetSelectedStudent();
        if (student == null)
        {
            ShowMessage("삭제할 학생을 목록에서 먼저 선택해 주세요.");
            return;
        }

        // 출석 기록까지 지워지므로 한 번 더 물어본다 (R-06)
        DialogResult answer = MessageBox.Show(this,
            $"{student.Id}번 {student.Name} 학생을 삭제할까요?\n이 학생의 출석 기록도 함께 삭제됩니다.",
            "삭제 확인", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

        if (answer != DialogResult.Yes)
        {
            ShowMessage("삭제를 취소했습니다.");
            return;
        }

        RemoveStudent(student);
    }

    private void RemoveStudent(Student student)
    {
        _studentService.Remove(student.Id);
        _attendanceService.RemoveByStudent(student.Id);   // R-06: 출석 기록도 함께 삭제

        RefreshStudentViews();
        if (SaveData())
        {
            ShowMessage($"{student.Id}번 {student.Name} 학생과 출석 기록을 삭제했습니다.");
        }
    }

    // 목록에서 학생을 클릭하면 이름 칸에 그 이름을 넣어 준다 (이름 수정을 쉽게 하려고)
    private void dgvStudents_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
        {
            return;   // 머리글(번호, 이름)을 클릭한 경우
        }

        object? value = dgvStudents.Rows[e.RowIndex].Cells[colStudentId.Index].Value;
        if (value is int id)
        {
            Student? student = _studentService.FindById(id);
            if (student != null)
            {
                txtName.Text = student.Name;
            }
        }
    }

    private Student? GetSelectedStudent()
    {
        if (dgvStudents.SelectedRows.Count == 0)
        {
            return null;
        }

        object? value = dgvStudents.SelectedRows[0].Cells[colStudentId.Index].Value;
        if (value is int id)
        {
            return _studentService.FindById(id);
        }

        return null;
    }

    private void LoadStudentGrid()
    {
        dgvStudents.Rows.Clear();
        foreach (Student student in _studentService.GetAll())
        {
            dgvStudents.Rows.Add(student.Id, student.Name);
        }

        KeepSortOrder(dgvStudents);

        // 새로 그린 뒤에는 아무도 선택되지 않은 상태로 시작한다
        dgvStudents.CurrentCell = null;
        dgvStudents.ClearSelection();
        txtName.Clear();
    }

    // 학생이 바뀌면 학생 이름이 보이는 곳을 모두 다시 그린다
    private void RefreshStudentViews()
    {
        LoadStudentGrid();
        LoadCheckGrid();
        LoadStudentCombo();
    }

    // ===== 출석 체크 탭 (F-05) =====

    private void dtpCheckDate_ValueChanged(object? sender, EventArgs e)
    {
        LoadCheckGrid();
    }

    // 날짜를 고르면 학생 목록을 보여 주고, 이미 체크한 상태가 있으면 미리 채운다 (R-03)
    private void LoadCheckGrid()
    {
        dgvCheck.EndEdit();

        DateOnly date = DateOnly.FromDateTime(dtpCheckDate.Value);
        List<AttendanceRecord> dayRecords = _attendanceService.GetByDate(date);

        dgvCheck.Rows.Clear();
        foreach (Student student in _studentService.GetAll())
        {
            AttendanceRecord? record = dayRecords.FirstOrDefault(r => r.StudentId == student.Id);

            string statusText = "";
            if (record != null && Enum.IsDefined(record.Status))
            {
                statusText = ToKorean(record.Status);
            }

            dgvCheck.Rows.Add(student.Id, student.Name, statusText);
        }

        KeepSortOrder(dgvCheck);
    }

    private void btnAllPresent_Click(object? sender, EventArgs e)
    {
        dgvCheck.EndEdit();

        foreach (DataGridViewRow row in dgvCheck.Rows)
        {
            row.Cells[colCheckStatus.Index].Value = "출석";
        }

        ShowMessage("모두 '출석'으로 채웠습니다. 다른 학생만 고친 뒤 [저장]을 눌러 주세요.");
    }

    private void btnSaveAttendance_Click(object? sender, EventArgs e)
    {
        dgvCheck.EndEdit();   // 아직 고르는 중인 칸이 있으면 먼저 확정한다

        if (dgvCheck.Rows.Count == 0)
        {
            ShowMessage("등록된 학생이 없습니다. 먼저 학생을 등록해 주세요.");
            return;
        }

        DateOnly date = DateOnly.FromDateTime(dtpCheckDate.Value);
        if (!_attendanceService.CanCheckDate(date))
        {
            ShowMessage("미래 날짜는 출석 체크할 수 없습니다.");
            return;
        }

        int savedCount = 0;
        foreach (DataGridViewRow row in dgvCheck.Rows)
        {
            AttendanceStatus? status = FromKorean(row.Cells[colCheckStatus.Index].Value as string);
            object? idValue = row.Cells[colCheckId.Index].Value;

            // 상태를 비워 둔 학생은 건너뛴다 (R-04: 체크하지 않은 날은 세지 않음)
            if (status == null || idValue is not int studentId)
            {
                continue;
            }

            if (_attendanceService.Check(studentId, date, status.Value))
            {
                savedCount++;
            }
        }

        if (savedCount == 0)
        {
            ShowMessage("상태를 고른 학생이 없습니다.");
            return;
        }

        LoadCheckGrid();
        if (SaveData())
        {
            ShowMessage($"{date:yyyy-MM-dd} {savedCount}명의 출석을 저장했습니다.");
        }
    }

    // ===== 출석 조회 탭 (F-06, F-07) =====

    private void dtpLookupDate_ValueChanged(object? sender, EventArgs e)
    {
        LoadByDateGrid();
    }

    private void cboStudent_SelectedIndexChanged(object? sender, EventArgs e)
    {
        LoadByStudentGrid();
    }

    private void LoadByDateGrid()
    {
        DateOnly date = DateOnly.FromDateTime(dtpLookupDate.Value);

        dgvByDate.Rows.Clear();
        foreach (AttendanceRecord record in _attendanceService.GetByDate(date))
        {
            string name = _studentService.FindById(record.StudentId)?.Name ?? "(알 수 없음)";
            dgvByDate.Rows.Add(record.StudentId, name, ToKorean(record.Status));
        }

        KeepSortOrder(dgvByDate);
    }

    // 학생 선택 상자를 다시 채운다. 고르고 있던 학생이 남아 있으면 그대로 둔다
    private void LoadStudentCombo()
    {
        int? selectedId = (cboStudent.SelectedItem as StudentItem)?.Id;

        cboStudent.Items.Clear();
        foreach (Student student in _studentService.GetAll())
        {
            cboStudent.Items.Add(new StudentItem(student.Id, student.Name));
        }

        int index = -1;
        for (int i = 0; i < cboStudent.Items.Count; i++)
        {
            if (cboStudent.Items[i] is StudentItem item && item.Id == selectedId)
            {
                index = i;
            }
        }

        if (index == -1 && cboStudent.Items.Count > 0)
        {
            index = 0;
        }

        cboStudent.SelectedIndex = index;
        LoadByStudentGrid();
    }

    private void LoadByStudentGrid()
    {
        dgvByStudent.Rows.Clear();

        if (cboStudent.SelectedItem is not StudentItem item)
        {
            return;
        }

        foreach (AttendanceRecord record in _attendanceService.GetByStudent(item.Id))
        {
            dgvByStudent.Rows.Add(record.Date.ToString("yyyy-MM-dd"), ToKorean(record.Status));
        }

        KeepSortOrder(dgvByStudent);
    }

    // ===== 출석 통계 탭 (F-08) =====

    private void LoadStatsGrid()
    {
        dgvStats.Rows.Clear();

        foreach (Student student in _studentService.GetAll())
        {
            AttendanceSummary summary = _attendanceService.GetSummary(student.Id);

            // 출석률은 글자("66.7%")가 아니라 숫자로 넣는다. 그래야 머리글을 눌러 정렬할 때 숫자 순서로 정렬된다.
            // 표시 모양은 Designer에서 정한다: 소수 첫째 자리(F1), 값이 없으면(null) "기록 없음" (R-07)
            int rowIndex = dgvStats.Rows.Add(
                student.Id, student.Name,
                summary.PresentCount, summary.LateCount, summary.AbsentCount, summary.EarlyLeaveCount);
            dgvStats.Rows[rowIndex].Cells[colStatsRate.Index].Value = summary.Rate;
        }

        KeepSortOrder(dgvStats);
    }

    // ===== 저장 / 도우미 =====

    // 데이터를 파일에 저장한다. 실패해도 프로그램은 멈추지 않고 안내만 한다 (NF-01)
    private bool SaveData()
    {
        try
        {
            _storage.Save(_data);
            return true;
        }
        catch (Exception ex)
        {
            ShowMessage($"저장하지 못했습니다: {ex.Message}");
            return false;
        }
    }

    // 창 아래쪽 안내 줄에 메시지를 보여 준다
    private void ShowMessage(string message)
    {
        lblMessage.Text = message;
    }

    // 사용자가 머리글을 눌러 정렬해 두었다면, 표를 다시 채운 뒤에도 같은 기준으로 다시 정렬한다.
    // (그러지 않으면 머리글에는 "이름순" 표시가 남아 있는데 실제 줄은 번호순이 된다)
    private static void KeepSortOrder(DataGridView grid)
    {
        if (grid.SortedColumn == null)
        {
            return;
        }

        ListSortDirection direction = grid.SortOrder == SortOrder.Descending
            ? ListSortDirection.Descending
            : ListSortDirection.Ascending;
        grid.Sort(grid.SortedColumn, direction);
    }

    // 출석 상태 → 화면에 보여 줄 한글
    private static string ToKorean(AttendanceStatus status)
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

    // 화면에서 고른 한글 → 출석 상태. 비어 있으면 null
    private static AttendanceStatus? FromKorean(string? text)
    {
        return text switch
        {
            "출석" => AttendanceStatus.Present,
            "지각" => AttendanceStatus.Late,
            "결석" => AttendanceStatus.Absent,
            "조퇴" => AttendanceStatus.EarlyLeave,
            _ => null
        };
    }

    // 학생 선택 상자에 넣을 항목. 이름이 같은 학생이 있을 수 있어서(R-02) 번호도 함께 보여 준다
    private sealed record StudentItem(int Id, string Name)
    {
        public override string ToString()
        {
            return $"{Id}번 {Name}";
        }
    }
}
