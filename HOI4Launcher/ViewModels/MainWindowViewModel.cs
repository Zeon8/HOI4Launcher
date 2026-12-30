using HOI4Launcher.Models;
using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

namespace HOI4Launcher.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    public DLCViewModel DLCViewModel { get; }
    public ModsViewModel ModsViewModel { get; }
    public SettingsViewModel SettingsViewModel { get; }
    private readonly Settings _settings;
    private readonly DlcFile _dlcFile;

    public MainWindowViewModel(Settings settings)
    {
        _settings = settings;
        _dlcFile = DlcFile.ReadAsync();
        DLCViewModel = new DLCViewModel(settings.GameDirectoryPath, _dlcFile);
        ModsViewModel = new ModsViewModel(_dlcFile);
        SettingsViewModel = new SettingsViewModel(settings);
    }

    public async void Run()
    {
        await SaveChangesAsync();

        string gameExecutable;
        if (OperatingSystem.IsWindows())
            gameExecutable = "hoi4.exe";
        else if (OperatingSystem.IsMacOS())
            gameExecutable = "hoi4.app";
        else
            gameExecutable = "hoi4";

        string fullPath = Path.Combine(_settings.GameDirectoryPath, gameExecutable);
        Process.Start(fullPath);
    }

    private async Task SaveChangesAsync()
    {
        _dlcFile.DisabledDLCs = DLCViewModel.GetDisabledDLCs();
        _dlcFile.EnabledMods = ModsViewModel.GetEnabledMods();
        await _dlcFile.SaveAsync();
    }
}
