using System.IO;
using System.Linq;

namespace HOI4Launcher.Utility;

public static class PictureUtillity
{
    public static string? FindPicture(string path)
    {
        var files = Directory.GetFiles(path).Where(f => f.EndsWith(".png") || f.EndsWith(".jpg") || f.EndsWith(".bmp"));
        return files.FirstOrDefault();
    }


}