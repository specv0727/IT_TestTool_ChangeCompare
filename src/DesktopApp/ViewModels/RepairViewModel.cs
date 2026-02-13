using Actions.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace DesktopApp.ViewModels;

public partial class RepairViewModel : ObservableObject
{
  [ObservableProperty] private string actions = string.Join(Environment.NewLine, new WindowsActionProvider().GetAvailableActions().Where(a => a.IsAvailable).Select(a => $"{a.Name}: {a.CommandPreview}"));
  [ObservableProperty] private string confirmationText = string.Empty;
  [ObservableProperty] private string output = "Preview-only in Sprint 1.";

  [RelayCommand]
  private void RunSelected()
  {
    if (!string.Equals(ConfirmationText, "RUN", StringComparison.Ordinal))
    {
      Output = "Type RUN to confirm.";
      return;
    }

    Output = "Execution pipeline will be implemented in Sprint 2.";
  }
}
