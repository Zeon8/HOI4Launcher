using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using HOI4Launcher.Models;
using HOI4Launcher.Services;

namespace HOI4Launcher.ViewModels;

public partial class ModsViewModel : ViewModelBase
{
    private readonly ModsService _modsService;
    private IEnumerable<Mod> _mods = [];

    public ModsViewModel(DlcFile dlcFile)
    {
        _modsService = new ModsService(dlcFile);
        _mods = _modsService.LoadMods();
    }

    public IEnumerable<Mod> ShowedMods
    {
        get
        {
            if (string.IsNullOrWhiteSpace(SearchText))
                return _mods;
            else
                return _mods.Where(mod => mod.Name.StartsWith(SearchText, true, null));
        }
    }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowedMods))]
    public partial string? SearchText { get; set; }

    public IEnumerable<string> GetEnabledMods()
    {
        return _mods.Where(mod => mod.Enabled).Select(mod => mod.FileName);
    }

    public void RefreshMods()
    {
        _mods = _modsService.LoadMods();
        OnPropertyChanged(nameof(ShowedMods));
    }
}
