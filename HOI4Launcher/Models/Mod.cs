using System.Collections.Generic;

namespace HOI4Launcher.Models;

public class Mod
{
    public string Name { get; }

    public string FileName { get; }

    public string? Picture { get; }

    public IEnumerable<string>? Tags { get; }

    public bool Enabled { get; set; }

    public Mod(string name, string fileName, string? picture, IEnumerable<string>? tags)
    {
        Name = name;
        FileName = fileName;
        Picture = picture;
        Tags = tags;
    }
}