using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;

namespace AttendanceManager.Data;

public class JsonStorage
{
    // 저장 형식 (설계 4.1)
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,                                  // 사람이 읽기 좋게 줄바꿈
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All), // 한글을 \uXXXX로 바꾸지 않고 그대로 저장 (NF-03)
        Converters = { new JsonStringEnumConverter() }         // enum을 숫자 대신 "Present" 같은 이름으로 저장
    };

    private readonly string _filePath;

    public JsonStorage(string filePath)
    {
        _filePath = filePath;
    }

    // 파일이 깨져 있어서 백업해 둔 경우, 그 백업 파일 경로. 문제가 없으면 null
    public string? BackupPath
    {
        get; private set;
    }

    // 파일에서 데이터를 불러온다 (F-09, NF-01)
    // 파일이 없으면 빈 데이터로 시작한다.
    // 파일이 깨져 있으면 덮어쓰지 않도록 .bak으로 백업해 두고 빈 데이터로 시작한다 (NF-02)
    public AppData Load()
    {
        BackupPath = null;

        if (!File.Exists(_filePath))
        {
            return new AppData();
        }

        try
        {
            string json = File.ReadAllText(_filePath);
            AppData data = JsonSerializer.Deserialize<AppData>(json, Options) ?? new AppData();

            // 파일에 "Students": null 처럼 적혀 있어도 프로그램이 멈추지 않게 한다
            data.Students ??= new();
            data.Records ??= new();
            return data;
        }
        catch (JsonException)
        {
            BackupPath = _filePath + ".bak";
            File.Copy(_filePath, BackupPath, overwrite: true);
            return new AppData();
        }
    }

    // 데이터를 파일에 저장한다 (F-09, NF-01)
    public void Save(AppData data)
    {
        string json = JsonSerializer.Serialize(data, Options);
        File.WriteAllText(_filePath, json);
    }
}
