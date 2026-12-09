using AttendanceManager.Data;

namespace AttendanceManager.WinForms;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();

        // 콘솔 버전과 같은 파일(사용자 데이터 폴더의 data.json)을 쓴다
        string dataFilePath = JsonStorage.DefaultFilePath;

        // 같은 파일을 쓰는 프로그램(콘솔 버전 포함)이 이미 켜져 있으면 실행하지 않는다.
        // 둘 다 켜져 있으면 나중에 저장한 쪽이 다른 쪽의 변경 내용을 덮어쓰기 때문이다.
        using DataFileLock? fileLock = DataFileLock.TryAcquire(dataFilePath);
        if (fileLock == null)
        {
            MessageBox.Show(
                "출석 관리 프로그램이 이미 실행 중입니다.\n" +
                "콘솔 버전과 창 버전은 같은 파일을 쓰므로 동시에 실행할 수 없습니다.\n" +
                "실행 중인 프로그램을 닫은 뒤 다시 실행해 주세요.",
                "알림", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        Application.Run(new MainForm(dataFilePath));
    }
}
