using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Reporting;
using Rules.Core;
using Rules.Windows;

namespace DesktopApp.ViewModels;

public partial class AnalyzeViewModel : ObservableObject
{
  private AnalysisResult? _last;

  [ObservableProperty] private string inputPath = string.Empty;
  [ObservableProperty] private string analysisSummary = "No analysis run.";
  [ObservableProperty] private string findingsText = string.Empty;

  [RelayCommand]
  private void Analyze()
  {
    if (!File.Exists(InputPath))
    {
      AnalysisSummary = "Input file not found.";
      return;
    }

    var csv = File.ReadAllText(InputPath);
    var rules = WindowsFirewallCsvParser.Parse(csv);
    var analyzer = new WindowsRuleAnalyzer();
    _last = analyzer.Analyze(rules);

    AnalysisSummary = _last.Summary;
    FindingsText = string.Join(Environment.NewLine, _last.Findings.Select(f => $"[{f.Severity}] {f.Category}: {f.Message} ({f.RuleName})"));
  }

  [RelayCommand]
  private void GenerateChangePlan()
  {
    if (_last is null)
    {
      FindingsText = "Run analysis first.";
      return;
    }

    FindingsText = ChangePlanExporter.ToMarkdown(_last);
  }
}
