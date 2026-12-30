using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using HOI4Launcher.Services;

namespace HOI4Launcher.Models;

public class DlcFile
{
    [JsonPropertyName("enabled_mods")]
    public IEnumerable<string> EnabledMods { get; set; }

    [JsonPropertyName("disabled_dlcs")]
    public IEnumerable<string> DisabledDLCs { get; set; }

    private static readonly string DlcLoadFilePath = ModsService.GameDataPath + "dlc_load.json";

    public DlcFile(IEnumerable<string> enabledMods, IEnumerable<string> disabledDLCs)
    {
        EnabledMods = enabledMods;
        DisabledDLCs = disabledDLCs;
    }

    public static DlcFile ReadAsync()
    {
        if (!File.Exists(DlcLoadFilePath))
            return new DlcFile([], []);

        var json = File.ReadAllText(DlcLoadFilePath);
        var file = JsonSerializer.Deserialize<DlcFile>(json, AppJsonContext.Default.DlcFile)!;
        return file;
    }

    public Task SaveAsync()
    {
        var json = JsonSerializer.Serialize(this, AppJsonContext.Default.DlcFile);
        return File.WriteAllTextAsync(Path.Join(ModsService.GameDataPath + "dlc_load.json"), json);
    }
}