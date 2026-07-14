using System.Text.Json;
using System.Text.Json.Serialization;
using WarehouseIoT.Domain;

namespace WarehouseIoT.Infrastructure;

public sealed class WarehouseStore
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly string _path;

    public WarehouseStore(string path)
    {
        _path = Path.GetFullPath(path);
    }

    public WarehouseState Load()
    {
        if (!File.Exists(_path))
        {
            var seeded = SeedData.Create();
            Save(seeded);
            return seeded;
        }

        var json = File.ReadAllText(_path);
        return JsonSerializer.Deserialize<WarehouseState>(json, SerializerOptions)
            ?? throw new InvalidDataException("Файл состояния склада поврежден.");
    }

    public void Save(WarehouseState state)
    {
        var directory = Path.GetDirectoryName(_path);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var temporaryPath = _path + ".tmp";
        File.WriteAllText(temporaryPath, JsonSerializer.Serialize(state, SerializerOptions));
        File.Move(temporaryPath, _path, overwrite: true);
    }

    public void Reset() => Save(SeedData.Create());
}

