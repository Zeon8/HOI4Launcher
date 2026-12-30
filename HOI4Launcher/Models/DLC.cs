namespace HOI4Launcher.Models;

public record Dlc
{
    public string Name { get; }

    public string Category { get; }

    public string FileName { get; }

    public string? Picture { get; }

    public bool Enabled { get; set; }

    public Dlc(string name, string category, string fileName, string? picture)
    {
        Name = name;
        Category = category;
        FileName = fileName;
        Picture = picture;
    }
}