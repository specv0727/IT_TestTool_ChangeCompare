using Rules.Core;
using Rules.Windows;

namespace Rules.Tests;

public class WindowsAnalyzerTests
{
  [Fact]
  public void Detects_Duplicate_Rules()
  {
    var rules = new[]
    {
      new FirewallRule("A","In","Allow","TCP","10.0.0.1","Any","443","Any", true),
      new FirewallRule("B","In","Allow","TCP","10.0.0.1","Any","443","Any", true)
    };

    var result = new WindowsRuleAnalyzer().Analyze(rules);

    Assert.Contains(result.Findings, f => f.Category == "Duplicate");
  }

  [Fact]
  public void Detects_Overly_Broad_Rules()
  {
    var rules = new[]
    {
      new FirewallRule("AnyAllow","In","Allow","Any","Any","Any","Any","Any", true)
    };

    var result = new WindowsRuleAnalyzer().Analyze(rules);

    Assert.Contains(result.Findings, f => f.Category == "OverlyBroad");
  }

  [Fact]
  public void Csv_Parses_Records()
  {
    var csv = "Name,Direction,Action,Protocol,LocalAddress,RemoteAddress,LocalPort,RemotePort,Enabled\nR1,In,Allow,TCP,Any,Any,443,Any,True";
    var rules = WindowsFirewallCsvParser.Parse(csv);

    Assert.Single(rules);
    Assert.Equal("R1", rules[0].Name);
  }
}
