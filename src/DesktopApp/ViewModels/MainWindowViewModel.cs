using CommunityToolkit.Mvvm.ComponentModel;

namespace DesktopApp.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
  [ObservableProperty] private AnalyzeViewModel analyze = new();
  [ObservableProperty] private RepairViewModel repair = new();
  [ObservableProperty] private ExportViewModel export = new();
  [ObservableProperty] private SettingsViewModel settings = new();
}
