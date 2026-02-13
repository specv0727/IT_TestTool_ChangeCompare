using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace DesktopApp.ViewModels;

public partial class ExportViewModel : ObservableObject
{
  [ObservableProperty] private string exportPath = "change-plan.md";
  [ObservableProperty] private string content = "Paste or generate change plan content first.";
  [ObservableProperty] private string result = string.Empty;

  [RelayCommand]
  private void ExportMarkdown()
  {
    File.WriteAllText(ExportPath, Content);
    Result = $"Wrote markdown to {ExportPath}";
  }

  [RelayCommand]
  private void ExportHtml()
  {
    var htmlPath = Path.ChangeExtension(ExportPath, ".html");
    var html = $"<html><body><pre>{System.Net.WebUtility.HtmlEncode(Content)}</pre></body></html>";
    File.WriteAllText(htmlPath, html);
    Result = $"Wrote HTML to {htmlPath}";
  }
}
