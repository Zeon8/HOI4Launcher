using CommunityToolkit.Mvvm.ComponentModel;
using HOI4Launcher.Models;

namespace HOI4Launcher.ViewModels;

public partial class SettingsViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial string GameDirectoryPath { get; set; }

    private readonly Settings _settings;

    public SettingsViewModel(Settings settings)
    {
        _settings = settings;
        GameDirectoryPath = settings.GameDirectoryPath;
    }

    public void Save()
    {
        _settings.GameDirectoryPath = GameDirectoryPath;
        _settings.Save();
    }
}