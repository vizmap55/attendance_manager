using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;
using AttendanceManager.Models;

namespace AttendanceManager.Data;

public class JsonStorage
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,                         
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
        Converters = { new JsonStringEnumConverter() }
    };

    public static string DefaultFilePath { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "AttendanceManager",
        "data.json");

    private readonly string _filePath;

    public JsonStorage(string filePath)
    {
        _filePath = filePath;
    }

    public string FilePath => _filePath;

    public string? BackupPath
    {
        get; private set;
    }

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

            data.Students ??= new();
            data.Records ??= new();

            data.Students.RemoveAll(s => s == null);
            data.Records.RemoveAll(r => r == null);
            foreach (Student student in data.Students)
            {
                student.Name ??= "";
            }

            return data;
        }
        catch (JsonException)
        {
            BackupPath = _filePath + ".bak";
            File.Copy(_filePath, BackupPath, overwrite: true);
            return new AppData();
        }
    }

    public void Save(AppData data)
    {
        string? folder = Path.GetDirectoryName(Path.GetFullPath(_filePath));
        if (folder != null)
        {
            Directory.CreateDirectory(folder);
        }

        string json = JsonSerializer.Serialize(data, Options);
        File.WriteAllText(_filePath, json);
    }
}
