using System.Text.Json;

namespace BarrelMonkeyApi.Storage;

/// <summary>
/// Generic local-filesystem persistence. Reads/writes a JSON array file.
/// A simple in-process lock keeps reads/writes safe across concurrent requests.
/// </summary>
public class JsonFileStore<T> where T : class
{
    private readonly string _filePath;
    private readonly object _lock = new();

    public JsonFileStore(string fileName)
    {
        var dataDir = Path.Combine(AppContext.BaseDirectory, "data");
        Directory.CreateDirectory(dataDir);
        _filePath = Path.Combine(dataDir, fileName);

        if (!File.Exists(_filePath))
        {
            File.WriteAllText(_filePath, "[]");
        }
    }

    public List<T> ReadAll()
    {
        lock (_lock)
        {
            var json = File.ReadAllText(_filePath);
            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<T>();
            }

            return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
        }
    }

    public void WriteAll(List<T> items)
    {
        lock (_lock)
        {
            var json = JsonSerializer.Serialize(items, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }
    }
}
