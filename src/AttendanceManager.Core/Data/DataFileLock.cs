using System.Security.Cryptography;
using System.Text;

namespace AttendanceManager.Data;

// 같은 데이터 파일을 쓰는 프로그램이 동시에 두 개 실행되지 않게 막는다.
// 두 프로그램이 같은 파일을 동시에 열어 두면, 나중에 저장한 쪽이 다른 쪽에서 바꾼 내용을 덮어쓰기 때문이다.
// (콘솔 버전과 WinForms 버전은 같은 파일을 쓰므로, 둘을 동시에 켜는 경우도 막는다)
//
// 운영체제가 관리하는 "이름 붙은 잠금(Mutex)"을 사용한다.
// 프로그램이 비정상 종료되어도 운영체제가 잠금을 자동으로 풀어 준다.
public sealed class DataFileLock : IDisposable
{
    private readonly Mutex _mutex;

    private DataFileLock(Mutex mutex)
    {
        _mutex = mutex;
    }

    // 잠금에 성공하면 잠금 객체를, 다른 프로그램이 이미 같은 파일을 쓰고 있으면 null을 돌려준다
    public static DataFileLock? TryAcquire(string dataFilePath)
    {
        // 잠금 이름에는 \ 같은 글자를 쓸 수 없어서, 파일 경로를 일정한 길이의 영문·숫자(해시)로 바꿔 이름을 만든다
        string fullPath = Path.GetFullPath(dataFilePath).ToLowerInvariant();
        string hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(fullPath)));

        var mutex = new Mutex(true, $"AttendanceManager.{hash}", out bool createdNew);
        if (!createdNew)
        {
            mutex.Dispose();   // 이미 다른 프로그램이 잠가 두었다
            return null;
        }

        return new DataFileLock(mutex);
    }

    // 프로그램이 끝날 때 잠금을 푼다
    public void Dispose()
    {
        _mutex.ReleaseMutex();
        _mutex.Dispose();
    }
}
