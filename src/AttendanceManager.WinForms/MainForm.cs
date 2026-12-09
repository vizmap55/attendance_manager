using System.ComponentModel;
using AttendanceManager.Data;
using AttendanceManager.Models;
using AttendanceManager.Services;

namespace AttendanceManager.WinForms;

public partial class MainForm : Form
{
    private readonly JsonStorage _storage;
    private readonly AppData _data;
    private readonly StudentService _studentService;
    private readonly AttendanceService _attendanceService;

    public MainForm(string dataFilePath)
    {
        InitializeComponent();

        _storage = new JsonStorage(dataFilePath);
        _data = _storage.Load();
        _studentService = new StudentService(_data.Students);
        _attendanceService = new AttendanceService(_data.Records);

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

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);

        dgvStudents.ClearSelection();

        if (_storage.BackupPath != null)
        {
            MessageBox.Show(this,
                $"저장 파일이 손상되어 빈 데이터로 시작합니다.\n기존 파일은 아래 위치에 보관했습니다.\n\n{_storage.BackupPath}",
                "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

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

    private void btnAdd_Click(object? sender, EventArgs e)
    {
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
        _attendanceService.RemoveByStudent(student.Id);

        RefreshStudentViews();
        if (SaveData())
        {
            ShowMessage($"{student.Id}번 {student.Name} 학생과 출석 기록을 삭제했습니다.");
        }
    }

    private void dgvStudents_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
        {
            return;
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

        dgvStudents.CurrentCell = null;
        dgvStudents.ClearSelection();
        txtName.Clear();
    }

    private void RefreshStudentViews()
    {
        LoadStudentGrid();
        LoadCheckGrid();
        LoadStudentCombo();
    }

    private void dtpCheckDate_ValueChanged(object? sender, EventArgs e)
    {
        LoadCheckGrid();
    }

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
        dgvCheck.EndEdit();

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

    private void LoadStatsGrid()
    {
        dgvStats.Rows.Clear();

        foreach (Student student in _studentService.GetAll())
        {
            AttendanceSummary summary = _attendanceService.GetSummary(student.Id);

            int rowIndex = dgvStats.Rows.Add(
                student.Id, student.Name,
                summary.PresentCount, summary.LateCount, summary.AbsentCount, summary.EarlyLeaveCount);
            dgvStats.Rows[rowIndex].Cells[colStatsRate.Index].Value = summary.Rate;
        }

        KeepSortOrder(dgvStats);
    }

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

    private void ShowMessage(string message)
    {
        lblMessage.Text = message;
    }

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

    private sealed record StudentItem(int Id, string Name)
    {
        public override string ToString()
        {
            return $"{Id}번 {Name}";
        }
    }
}
