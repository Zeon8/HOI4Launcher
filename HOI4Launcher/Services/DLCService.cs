using System.Collections.Generic;
using System.IO;
using System.Linq;
using Avalonia.Media.Imaging;
using HOI4Launcher.Models;
using HOI4Launcher.Utility;

namespace HOI4Launcher.Services;

public partial class DLCService
{
    private readonly string _gameDirectory;
    private readonly DlcFile _file;

    public DLCService(string gameDirectory, DlcFile file)
    {
        _gameDirectory = gameDirectory;
        _file = file;
    }

    public IEnumerable<Dlc> LoadDLCs()
    {
        var dlcs = new List<Dlc>();
        var directory = new DirectoryInfo(Path.Combine(_gameDirectory,"dlc/"));
        foreach (FileInfo file in directory.GetFiles("*.dlc", SearchOption.AllDirectories))
        {
            var text = File.ReadAllText(file.FullName);

            string name = text.ParseValue("name");
            string category = text.ParseValue("category").FormatCategory();
            string fileName = GetRelativePath(file.FullName);

            string? picture = PictureUtillity.FindPicture(file.Directory!.FullName);
            var dlc = new Dlc(name, category, fileName, picture)
            {
                Enabled = !_file.DisabledDLCs.Contains(fileName)
            };

            dlcs.Add(dlc);
        }
        return dlcs;
    }

    private static string GetRelativePath(string name)
    {
        var index = name.IndexOf("dlc");
        return name[index..].Replace('\\', '/');
    }
}