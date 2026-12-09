using System.Security.Cryptography;
using System.Text;

namespace AttendanceManager.Data;

public sealed class DataFileLock : IDisposable
{
    private readonly Mutex _mutex;

    private DataFileLock(Mutex mutex)
    {
        _mutex = mutex;
    }

    public static DataFileLock? TryAcquire(string dataFilePath)
    {
        string fullPath = Path.GetFullPath(dataFilePath).ToLowerInvariant();
        string hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(fullPath)));

        var mutex = new Mutex(true, $"AttendanceManager.{hash}", out bool createdNew);
        if (!createdNew)
        {
            mutex.Dispose();
            return null;
        }

        return new DataFileLock(mutex);
    }

    public void Dispose()
    {
        _mutex.ReleaseMutex();
        _mutex.Dispose();
    }
}
