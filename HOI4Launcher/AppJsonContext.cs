using HOI4Launcher.Models;
using System.Text.Json.Serialization;

namespace HOI4Launcher;

[JsonSourceGenerationOptions]
[JsonSerializable(typeof(Settings))]
[JsonSerializable(typeof(DlcFile))]
public partial class AppJsonContext : JsonSerializerContext;