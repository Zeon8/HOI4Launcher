using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using HOI4Launcher.Models;
using HOI4Launcher.ViewModels;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace HOI4Launcher.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Opened += OnOpened;
    }

    public async void OnOpened(object? sender, EventArgs args)
    {
        if (await LoadSettings() is Settings settings)
            DataContext = new MainWindowViewModel(settings);
        else
        {
            await MessageBoxManager.GetMessageBoxStandard(new()
            {
                ContentTitle = "Error loading",
                ContentMessage = "Cannot start launcher without specifying the path to the game directry",
                ButtonDefinitions = ButtonEnum.Ok,
                Icon = MsBox.Avalonia.Enums.Icon.Error,
                ShowInCenter = true,
            }).ShowWindowDialogAsync(this);

            Close();
        }
    }

    private async Task<Settings?> LoadSettings()
    {
        if (Settings.Read() is not Settings settings)
        {
            string? path = await GetGameDirectory();
            if (string.IsNullOrWhiteSpace(path))
                return null;

            settings = new Settings(path);
            settings.Save();
        }
        return settings;
    }

    private async Task<string?> GetGameDirectory()
    {
        if (File.Exists("hoi4.exe") || File.Exists("hoi.app"))
            return Directory.GetCurrentDirectory();

        if (await AskAboutSpecifying() == ButtonResult.Cancel)
            return null;

        return await OpenDialog();
    }

    private async Task<ButtonResult> AskAboutSpecifying()
    {
        return await MessageBoxManager.GetMessageBoxStandard(new()
        {
            ContentTitle = "Notice",
            ContentMessage = "As you started launcher for first time, please specify path to the game directory",
            ButtonDefinitions = ButtonEnum.OkCancel,
            Icon = MsBox.Avalonia.Enums.Icon.Folder
        }).ShowWindowDialogAsync(this);
    }

    private async Task<string?> OpenDialog()
    {
        TopLevel topLevel = GetTopLevel(this)!;
        IReadOnlyList<IStorageFolder> files = await topLevel.StorageProvider.OpenFolderPickerAsync(new()
        {
            Title = "Select HOI4 folder",
            AllowMultiple = false
        });
        return files.FirstOrDefault()?.TryGetLocalPath();
    }

    public async void OnSelectDirectoryClicked(object? sender, RoutedEventArgs args)
    {
        string? path = await OpenDialog();
        if (string.IsNullOrWhiteSpace(path))
            return;

        var vm = (MainWindowViewModel)DataContext!;
        vm.SettingsViewModel.GameDirectoryPath = path;
    }
}