using System.IO;
using System.Text.Json;

namespace HOI4Launcher.Models;

public class Settings
{
    public string GameDirectoryPath { get; set; }

    public Settings(string gameDirectoryPath)
    {
        GameDirectoryPath = gameDirectoryPath;
    }

    public static Settings? Read()
    {
        if (File.Exists("settings.json"))
        {
            var settings = JsonSerializer.Deserialize(File.ReadAllText("settings.json"), AppJsonContext.Default.Settings);
            if(settings is not null)
                return settings;
        }
        return null;
    }

    public void Save()
    {
        var json = JsonSerializer.Serialize(this, AppJsonContext.Default.Settings);
        File.WriteAllText("settings.json", json);
    }
}

