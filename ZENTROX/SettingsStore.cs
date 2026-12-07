using System.Text.Json;

namespace ZENTROX;

public sealed class ZentSettings
{
    public int FpsLimit { get; set; } = 120;
    public string Resolution { get; set; } = "1280 × 720";
    public bool Fullscreen { get; set; } = true;
    public bool ShowFps { get; set; } = true;
    public Dictionary<string, string> KeyBindings { get; set; } = new();
    public Dictionary<string, ControlPosition> ControlPositions { get; set; } = new();
}

public sealed class ControlPosition
{
    public double X { get; set; }
    public double Y { get; set; }
}

public static class SettingsStore
{
    private static readonly string Folder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ZENTROX");
    private static readonly string FilePath = Path.Combine(Folder, "settings.json");
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public static async Task<ZentSettings> LoadAsync()
    {
        try
        {
            if (!File.Exists(FilePath)) return new ZentSettings();
            var json = await File.ReadAllTextAsync(FilePath);
            var settings = JsonSerializer.Deserialize<ZentSettings>(json) ?? new ZentSettings();
            settings.KeyBindings ??= new Dictionary<string, string>();
            settings.ControlPositions ??= new Dictionary<string, ControlPosition>();
            return settings;
        }
        catch (JsonException)
        {
            return new ZentSettings();
        }
        catch (IOException)
        {
            return new ZentSettings();
        }
    }

    public static async Task SaveAsync(ZentSettings settings)
    {
        Directory.CreateDirectory(Folder);
        var json = JsonSerializer.Serialize(settings, JsonOptions);
        await File.WriteAllTextAsync(FilePath, json);
    }

    public static string SettingsFilePath => FilePath;
}
