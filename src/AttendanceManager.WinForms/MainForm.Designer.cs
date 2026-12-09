namespace AttendanceManager.WinForms;

partial class MainForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        tabMain = new TabControl();
        tabStudents = new TabPage();
        lblStudentHelp = new Label();
        btnRemove = new Button();
        btnRename = new Button();
        btnAdd = new Button();
        txtName = new TextBox();
        lblName = new Label();
        dgvStudents = new DataGridView();
        colStudentId = new DataGridViewTextBoxColumn();
        colStudentName = new DataGridViewTextBoxColumn();
        tabCheck = new TabPage();
        dgvCheck = new DataGridView();
        colCheckId = new DataGridViewTextBoxColumn();
        colCheckName = new DataGridViewTextBoxColumn();
        colCheckStatus = new DataGridViewComboBoxColumn();
        lblCheckHelp = new Label();
        btnSaveAttendance = new Button();
        btnAllPresent = new Button();
        dtpCheckDate = new DateTimePicker();
        lblCheckDate = new Label();
        tabLookup = new TabPage();
        grpByStudent = new GroupBox();
        dgvByStudent = new DataGridView();
        colRecordDate = new DataGridViewTextBoxColumn();
        colRecordStatus = new DataGridViewTextBoxColumn();
        cboStudent = new ComboBox();
        grpByDate = new GroupBox();
        dgvByDate = new DataGridView();
        colDateId = new DataGridViewTextBoxColumn();
        colDateName = new DataGridViewTextBoxColumn();
        colDateStatus = new DataGridViewTextBoxColumn();
        dtpLookupDate = new DateTimePicker();
        tabStats = new TabPage();
        dgvStats = new DataGridView();
        colStatsId = new DataGridViewTextBoxColumn();
        colStatsName = new DataGridViewTextBoxColumn();
        colStatsPresent = new DataGridViewTextBoxColumn();
        colStatsLate = new DataGridViewTextBoxColumn();
        colStatsAbsent = new DataGridViewTextBoxColumn();
        colStatsEarlyLeave = new DataGridViewTextBoxColumn();
        colStatsRate = new DataGridViewTextBoxColumn();
        lblStatsHelp = new Label();
        lblMessage = new Label();
        tabMain.SuspendLayout();
        tabStudents.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
        tabCheck.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvCheck).BeginInit();
        tabLookup.SuspendLayout();
        grpByStudent.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvByStudent).BeginInit();
        grpByDate.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvByDate).BeginInit();
        tabStats.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvStats).BeginInit();
        SuspendLayout();
        //
        // tabMain
        //
        tabMain.Controls.Add(tabStudents);
        tabMain.Controls.Add(tabCheck);
        tabMain.Controls.Add(tabLookup);
        tabMain.Controls.Add(tabStats);
        tabMain.Location = new Point(12, 12);
        tabMain.Name = "tabMain";
        tabMain.SelectedIndex = 0;
        tabMain.Size = new Size(796, 496);
        tabMain.TabIndex = 0;
        tabMain.SelectedIndexChanged += tabMain_SelectedIndexChanged;
        //
        // tabStudents
        //
        tabStudents.Controls.Add(lblStudentHelp);
        tabStudents.Controls.Add(btnRemove);
        tabStudents.Controls.Add(btnRename);
        tabStudents.Controls.Add(btnAdd);
        tabStudents.Controls.Add(txtName);
        tabStudents.Controls.Add(lblName);
        tabStudents.Controls.Add(dgvStudents);
        tabStudents.Location = new Point(4, 28);
        tabStudents.Name = "tabStudents";
        tabStudents.Padding = new Padding(3);
        tabStudents.Size = new Size(788, 464);
        tabStudents.TabIndex = 0;
        tabStudents.Text = "학생 관리";
        tabStudents.UseVisualStyleBackColor = true;
        //
        // lblStudentHelp
        //
        lblStudentHelp.ForeColor = SystemColors.GrayText;
        lblStudentHelp.Location = new Point(460, 140);
        lblStudentHelp.Name = "lblStudentHelp";
        lblStudentHelp.Size = new Size(310, 120);
        lblStudentHelp.TabIndex = 6;
        lblStudentHelp.Text = "• 등록: 이름 입력 → [등록]\r\n• 수정: 학생 선택 → 새 이름 입력 → [이름 수정]\r\n• 삭제: 학생 선택 → [삭제]\r\n   (출석 기록도 함께 삭제됩니다)";
        //
        // btnRemove
        //
        btnRemove.Location = new Point(664, 86);
        btnRemove.Name = "btnRemove";
        btnRemove.Size = new Size(96, 34);
        btnRemove.TabIndex = 5;
        btnRemove.Text = "삭제";
        btnRemove.UseVisualStyleBackColor = true;
        btnRemove.Click += btnRemove_Click;
        //
        // btnRename
        //
        btnRename.Location = new Point(562, 86);
        btnRename.Name = "btnRename";
        btnRename.Size = new Size(96, 34);
        btnRename.TabIndex = 4;
        btnRename.Text = "이름 수정";
        btnRename.UseVisualStyleBackColor = true;
        btnRename.Click += btnRename_Click;
        //
        // btnAdd
        //
        btnAdd.Location = new Point(460, 86);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(96, 34);
        btnAdd.TabIndex = 3;
        btnAdd.Text = "등록";
        btnAdd.UseVisualStyleBackColor = true;
        btnAdd.Click += btnAdd_Click;
        //
        // txtName
        //
        txtName.Location = new Point(460, 46);
        txtName.Name = "txtName";
        txtName.Size = new Size(300, 25);
        txtName.TabIndex = 2;
        //
        // lblName
        //
        lblName.AutoSize = true;
        lblName.Location = new Point(460, 20);
        lblName.Name = "lblName";
        lblName.Size = new Size(37, 19);
        lblName.TabIndex = 1;
        lblName.Text = "이름";
        //
        // dgvStudents
        //
        dgvStudents.AllowUserToAddRows = false;
        dgvStudents.AllowUserToDeleteRows = false;
        dgvStudents.AllowUserToResizeRows = false;
        dgvStudents.BackgroundColor = SystemColors.Window;
        dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvStudents.Columns.AddRange(new DataGridViewColumn[] { colStudentId, colStudentName });
        dgvStudents.Location = new Point(16, 16);
        dgvStudents.MultiSelect = false;
        dgvStudents.Name = "dgvStudents";
        dgvStudents.ReadOnly = true;
        dgvStudents.RowHeadersVisible = false;
        dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvStudents.Size = new Size(420, 430);
        dgvStudents.TabIndex = 0;
        dgvStudents.CellClick += dgvStudents_CellClick;
        //
        // colStudentId
        //
        colStudentId.HeaderText = "번호";
        colStudentId.Name = "colStudentId";
        colStudentId.ReadOnly = true;
        colStudentId.Width = 80;
        //
        // colStudentName
        //
        colStudentName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colStudentName.HeaderText = "이름";
        colStudentName.Name = "colStudentName";
        colStudentName.ReadOnly = true;
        //
        // tabCheck
        //
        tabCheck.Controls.Add(dgvCheck);
        tabCheck.Controls.Add(lblCheckHelp);
        tabCheck.Controls.Add(btnSaveAttendance);
        tabCheck.Controls.Add(btnAllPresent);
        tabCheck.Controls.Add(dtpCheckDate);
        tabCheck.Controls.Add(lblCheckDate);
        tabCheck.Location = new Point(4, 28);
        tabCheck.Name = "tabCheck";
        tabCheck.Padding = new Padding(3);
        tabCheck.Size = new Size(788, 464);
        tabCheck.TabIndex = 1;
        tabCheck.Text = "출석 체크";
        tabCheck.UseVisualStyleBackColor = true;
        //
        // dgvCheck
        //
        dgvCheck.AllowUserToAddRows = false;
        dgvCheck.AllowUserToDeleteRows = false;
        dgvCheck.AllowUserToResizeRows = false;
        dgvCheck.BackgroundColor = SystemColors.Window;
        dgvCheck.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvCheck.Columns.AddRange(new DataGridViewColumn[] { colCheckId, colCheckName, colCheckStatus });
        dgvCheck.EditMode = DataGridViewEditMode.EditOnEnter;
        dgvCheck.Location = new Point(16, 60);
        dgvCheck.MultiSelect = false;
        dgvCheck.Name = "dgvCheck";
        dgvCheck.RowHeadersVisible = false;
        dgvCheck.Size = new Size(750, 386);
        dgvCheck.TabIndex = 5;
        //
        // colCheckId
        //
        colCheckId.HeaderText = "번호";
        colCheckId.Name = "colCheckId";
        colCheckId.ReadOnly = true;
        colCheckId.Width = 80;
        //
        // colCheckName
        //
        colCheckName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colCheckName.HeaderText = "이름";
        colCheckName.Name = "colCheckName";
        colCheckName.ReadOnly = true;
        //
        // colCheckStatus
        //
        colCheckStatus.HeaderText = "상태";
        colCheckStatus.Items.AddRange(new object[] { "", "출석", "지각", "결석", "조퇴" });
        colCheckStatus.Name = "colCheckStatus";
        colCheckStatus.Width = 150;
        //
        // lblCheckHelp
        //
        lblCheckHelp.AutoSize = true;
        lblCheckHelp.ForeColor = SystemColors.GrayText;
        lblCheckHelp.Location = new Point(480, 21);
        lblCheckHelp.Name = "lblCheckHelp";
        lblCheckHelp.Size = new Size(254, 19);
        lblCheckHelp.TabIndex = 4;
        lblCheckHelp.Text = "상태를 비워 둔 학생은 저장되지 않습니다.";
        //
        // btnSaveAttendance
        //
        btnSaveAttendance.Location = new Point(352, 14);
        btnSaveAttendance.Name = "btnSaveAttendance";
        btnSaveAttendance.Size = new Size(110, 34);
        btnSaveAttendance.TabIndex = 3;
        btnSaveAttendance.Text = "저장";
        btnSaveAttendance.UseVisualStyleBackColor = true;
        btnSaveAttendance.Click += btnSaveAttendance_Click;
        //
        // btnAllPresent
        //
        btnAllPresent.Location = new Point(236, 14);
        btnAllPresent.Name = "btnAllPresent";
        btnAllPresent.Size = new Size(110, 34);
        btnAllPresent.TabIndex = 2;
        btnAllPresent.Text = "모두 출석";
        btnAllPresent.UseVisualStyleBackColor = true;
        btnAllPresent.Click += btnAllPresent_Click;
        //
        // dtpCheckDate
        //
        dtpCheckDate.CustomFormat = "yyyy-MM-dd";
        dtpCheckDate.Format = DateTimePickerFormat.Custom;
        dtpCheckDate.Location = new Point(70, 18);
        dtpCheckDate.Name = "dtpCheckDate";
        dtpCheckDate.Size = new Size(140, 25);
        dtpCheckDate.TabIndex = 1;
        dtpCheckDate.ValueChanged += dtpCheckDate_ValueChanged;
        //
        // lblCheckDate
        //
        lblCheckDate.AutoSize = true;
        lblCheckDate.Location = new Point(16, 21);
        lblCheckDate.Name = "lblCheckDate";
        lblCheckDate.Size = new Size(37, 19);
        lblCheckDate.TabIndex = 0;
        lblCheckDate.Text = "날짜";
        //
        // tabLookup
        //
        tabLookup.Controls.Add(grpByStudent);
        tabLookup.Controls.Add(grpByDate);
        tabLookup.Location = new Point(4, 28);
        tabLookup.Name = "tabLookup";
        tabLookup.Padding = new Padding(3);
        tabLookup.Size = new Size(788, 464);
        tabLookup.TabIndex = 2;
        tabLookup.Text = "출석 조회";
        tabLookup.UseVisualStyleBackColor = true;
        //
        // grpByStudent
        //
        grpByStudent.Controls.Add(dgvByStudent);
        grpByStudent.Controls.Add(cboStudent);
        grpByStudent.Location = new Point(400, 10);
        grpByStudent.Name = "grpByStudent";
        grpByStudent.Size = new Size(370, 440);
        grpByStudent.TabIndex = 1;
        grpByStudent.TabStop = false;
        grpByStudent.Text = "학생별 조회";
        //
        // dgvByStudent
        //
        dgvByStudent.AllowUserToAddRows = false;
        dgvByStudent.AllowUserToDeleteRows = false;
        dgvByStudent.AllowUserToResizeRows = false;
        dgvByStudent.BackgroundColor = SystemColors.Window;
        dgvByStudent.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvByStudent.Columns.AddRange(new DataGridViewColumn[] { colRecordDate, colRecordStatus });
        dgvByStudent.Location = new Point(16, 68);
        dgvByStudent.MultiSelect = false;
        dgvByStudent.Name = "dgvByStudent";
        dgvByStudent.ReadOnly = true;
        dgvByStudent.RowHeadersVisible = false;
        dgvByStudent.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvByStudent.Size = new Size(338, 356);
        dgvByStudent.TabIndex = 1;
        //
        // colRecordDate
        //
        colRecordDate.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colRecordDate.HeaderText = "날짜";
        colRecordDate.Name = "colRecordDate";
        colRecordDate.ReadOnly = true;
        //
        // colRecordStatus
        //
        colRecordStatus.HeaderText = "상태";
        colRecordStatus.Name = "colRecordStatus";
        colRecordStatus.ReadOnly = true;
        //
        // cboStudent
        //
        cboStudent.DropDownStyle = ComboBoxStyle.DropDownList;
        cboStudent.FormattingEnabled = true;
        cboStudent.Location = new Point(16, 30);
        cboStudent.Name = "cboStudent";
        cboStudent.Size = new Size(220, 25);
        cboStudent.TabIndex = 0;
        cboStudent.SelectedIndexChanged += cboStudent_SelectedIndexChanged;
        //
        // grpByDate
        //
        grpByDate.Controls.Add(dgvByDate);
        grpByDate.Controls.Add(dtpLookupDate);
        grpByDate.Location = new Point(16, 10);
        grpByDate.Name = "grpByDate";
        grpByDate.Size = new Size(370, 440);
        grpByDate.TabIndex = 0;
        grpByDate.TabStop = false;
        grpByDate.Text = "날짜별 조회";
        //
        // dgvByDate
        //
        dgvByDate.AllowUserToAddRows = false;
        dgvByDate.AllowUserToDeleteRows = false;
        dgvByDate.AllowUserToResizeRows = false;
        dgvByDate.BackgroundColor = SystemColors.Window;
        dgvByDate.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvByDate.Columns.AddRange(new DataGridViewColumn[] { colDateId, colDateName, colDateStatus });
        dgvByDate.Location = new Point(16, 68);
        dgvByDate.MultiSelect = false;
        dgvByDate.Name = "dgvByDate";
        dgvByDate.ReadOnly = true;
        dgvByDate.RowHeadersVisible = false;
        dgvByDate.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvByDate.Size = new Size(338, 356);
        dgvByDate.TabIndex = 1;
        //
        // colDateId
        //
        colDateId.HeaderText = "번호";
        colDateId.Name = "colDateId";
        colDateId.ReadOnly = true;
        colDateId.Width = 70;
        //
        // colDateName
        //
        colDateName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colDateName.HeaderText = "이름";
        colDateName.Name = "colDateName";
        colDateName.ReadOnly = true;
        //
        // colDateStatus
        //
        colDateStatus.HeaderText = "상태";
        colDateStatus.Name = "colDateStatus";
        colDateStatus.ReadOnly = true;
        colDateStatus.Width = 80;
        //
        // dtpLookupDate
        //
        dtpLookupDate.CustomFormat = "yyyy-MM-dd";
        dtpLookupDate.Format = DateTimePickerFormat.Custom;
        dtpLookupDate.Location = new Point(16, 30);
        dtpLookupDate.Name = "dtpLookupDate";
        dtpLookupDate.Size = new Size(140, 25);
        dtpLookupDate.TabIndex = 0;
        dtpLookupDate.ValueChanged += dtpLookupDate_ValueChanged;
        //
        // tabStats
        //
        tabStats.Controls.Add(dgvStats);
        tabStats.Controls.Add(lblStatsHelp);
        tabStats.Location = new Point(4, 28);
        tabStats.Name = "tabStats";
        tabStats.Padding = new Padding(3);
        tabStats.Size = new Size(788, 464);
        tabStats.TabIndex = 3;
        tabStats.Text = "출석 통계";
        tabStats.UseVisualStyleBackColor = true;
        //
        // dgvStats
        //
        dgvStats.AllowUserToAddRows = false;
        dgvStats.AllowUserToDeleteRows = false;
        dgvStats.AllowUserToResizeRows = false;
        dgvStats.BackgroundColor = SystemColors.Window;
        dgvStats.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvStats.Columns.AddRange(new DataGridViewColumn[] { colStatsId, colStatsName, colStatsPresent, colStatsLate, colStatsAbsent, colStatsEarlyLeave, colStatsRate });
        dgvStats.Location = new Point(16, 46);
        dgvStats.MultiSelect = false;
        dgvStats.Name = "dgvStats";
        dgvStats.ReadOnly = true;
        dgvStats.RowHeadersVisible = false;
        dgvStats.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvStats.Size = new Size(750, 400);
        dgvStats.TabIndex = 1;
        //
        // colStatsId
        //
        colStatsId.HeaderText = "번호";
        colStatsId.Name = "colStatsId";
        colStatsId.ReadOnly = true;
        colStatsId.Width = 70;
        //
        // colStatsName
        //
        colStatsName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colStatsName.HeaderText = "이름";
        colStatsName.Name = "colStatsName";
        colStatsName.ReadOnly = true;
        //
        // colStatsPresent
        //
        colStatsPresent.HeaderText = "출석";
        colStatsPresent.Name = "colStatsPresent";
        colStatsPresent.ReadOnly = true;
        colStatsPresent.Width = 70;
        //
        // colStatsLate
        //
        colStatsLate.HeaderText = "지각";
        colStatsLate.Name = "colStatsLate";
        colStatsLate.ReadOnly = true;
        colStatsLate.Width = 70;
        //
        // colStatsAbsent
        //
        colStatsAbsent.HeaderText = "결석";
        colStatsAbsent.Name = "colStatsAbsent";
        colStatsAbsent.ReadOnly = true;
        colStatsAbsent.Width = 70;
        //
        // colStatsEarlyLeave
        //
        colStatsEarlyLeave.HeaderText = "조퇴";
        colStatsEarlyLeave.Name = "colStatsEarlyLeave";
        colStatsEarlyLeave.ReadOnly = true;
        colStatsEarlyLeave.Width = 70;
        //
        // colStatsRate
        //
        dataGridViewCellStyle1.Format = "F1";
        dataGridViewCellStyle1.NullValue = "기록 없음";
        colStatsRate.DefaultCellStyle = dataGridViewCellStyle1;
        colStatsRate.HeaderText = "출석률(%)";
        colStatsRate.Name = "colStatsRate";
        colStatsRate.ReadOnly = true;
        colStatsRate.Width = 110;
        //
        // lblStatsHelp
        //
        lblStatsHelp.AutoSize = true;
        lblStatsHelp.ForeColor = SystemColors.GrayText;
        lblStatsHelp.Location = new Point(16, 16);
        lblStatsHelp.Name = "lblStatsHelp";
        lblStatsHelp.Size = new Size(520, 19);
        lblStatsHelp.TabIndex = 0;
        lblStatsHelp.Text = "출석률 = (출석 + 지각 + 조퇴) ÷ 체크한 날 수 × 100   (체크하지 않은 날은 세지 않습니다)";
        //
        // lblMessage
        //
        lblMessage.BorderStyle = BorderStyle.FixedSingle;
        lblMessage.Location = new Point(12, 518);
        lblMessage.Name = "lblMessage";
        lblMessage.Size = new Size(796, 30);
        lblMessage.TabIndex = 1;
        lblMessage.TextAlign = ContentAlignment.MiddleLeft;
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(820, 560);
        Controls.Add(lblMessage);
        Controls.Add(tabMain);
        Font = new Font("Malgun Gothic", 10F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "학생 출석 관리";
        tabMain.ResumeLayout(false);
        tabStudents.ResumeLayout(false);
        tabStudents.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
        tabCheck.ResumeLayout(false);
        tabCheck.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvCheck).EndInit();
        tabLookup.ResumeLayout(false);
        grpByStudent.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvByStudent).EndInit();
        grpByDate.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvByDate).EndInit();
        tabStats.ResumeLayout(false);
        tabStats.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvStats).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private TabControl tabMain;
    private TabPage tabStudents;
    private TabPage tabCheck;
    private TabPage tabLookup;
    private TabPage tabStats;
    private DataGridView dgvStudents;
    private DataGridViewTextBoxColumn colStudentId;
    private DataGridViewTextBoxColumn colStudentName;
    private Label lblName;
    private TextBox txtName;
    private Button btnAdd;
    private Button btnRename;
    private Button btnRemove;
    private Label lblStudentHelp;
    private Label lblCheckDate;
    private DateTimePicker dtpCheckDate;
    private Button btnAllPresent;
    private Button btnSaveAttendance;
    private Label lblCheckHelp;
    private DataGridView dgvCheck;
    private DataGridViewTextBoxColumn colCheckId;
    private DataGridViewTextBoxColumn colCheckName;
    private DataGridViewComboBoxColumn colCheckStatus;
    private GroupBox grpByDate;
    private DateTimePicker dtpLookupDate;
    private DataGridView dgvByDate;
    private DataGridViewTextBoxColumn colDateId;
    private DataGridViewTextBoxColumn colDateName;
    private DataGridViewTextBoxColumn colDateStatus;
    private GroupBox grpByStudent;
    private ComboBox cboStudent;
    private DataGridView dgvByStudent;
    private DataGridViewTextBoxColumn colRecordDate;
    private DataGridViewTextBoxColumn colRecordStatus;
    private Label lblStatsHelp;
    private DataGridView dgvStats;
    private DataGridViewTextBoxColumn colStatsId;
    private DataGridViewTextBoxColumn colStatsName;
    private DataGridViewTextBoxColumn colStatsPresent;
    private DataGridViewTextBoxColumn colStatsLate;
    private DataGridViewTextBoxColumn colStatsAbsent;
    private DataGridViewTextBoxColumn colStatsEarlyLeave;
    private DataGridViewTextBoxColumn colStatsRate;
    private Label lblMessage;
}
