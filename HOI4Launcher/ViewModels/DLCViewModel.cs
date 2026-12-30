using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using HOI4Launcher.Models;
using HOI4Launcher.Services;

namespace HOI4Launcher.ViewModels;

public partial class DLCViewModel : ViewModelBase
{
    public DLCViewModel(string gameDirectory, DlcFile dlcFile)
    {
        var dlcsService = new DLCService(gameDirectory, dlcFile);
        DLCs = dlcsService.LoadDLCs().ToList();
    }

    [ObservableProperty] 
    public partial IEnumerable<Dlc> DLCs { get; set; }

    public IEnumerable<string> GetDisabledDLCs() => DLCs.Where(dlc => !dlc.Enabled).Select(dlc => dlc.FileName);
}