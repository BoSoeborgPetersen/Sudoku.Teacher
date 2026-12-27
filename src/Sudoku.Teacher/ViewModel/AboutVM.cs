using Windows.Storage;
using Windows.System;

namespace Sudoku.Teacher.ViewModel;

public partial class AboutVM : ObservableObject
{
    /// <summary>The licenses of the libraries that the application is distributed with.</summary>
    public static readonly string LicensesPath = Path.Combine(AppContext.BaseDirectory, "Licenses", "ThirdPartyNotices.txt");

    [ObservableProperty]
    public partial bool Show { get; set; }

    public static string Version => $"Version {typeof(AboutVM).Assembly.GetName().Version?.ToString(3)}";

    public void Open() => Show = true;
    public void Close() => Show = false;

    [RelayCommand]
    private async Task ShowLicenses() => await Launcher.LaunchFileAsync(await StorageFile.GetFileFromPathAsync(LicensesPath));
}
