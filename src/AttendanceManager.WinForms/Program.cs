using AttendanceManager.Data;

namespace AttendanceManager.WinForms;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        string dataFilePath = JsonStorage.DefaultFilePath;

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
