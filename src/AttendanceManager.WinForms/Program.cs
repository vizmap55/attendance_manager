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
        Application.Run(new MainForm(JsonStorage.DefaultFilePath));
    }
}
