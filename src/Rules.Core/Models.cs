namespace Rules.Core;

public enum Severity
{
  Low,
  Medium,
  High
}

public sealed record FirewallRule(
  string Name,
  string Direction,
  string Action,
  string Protocol,
  string LocalAddress,
  string RemoteAddress,
  string LocalPort,
  string RemotePort,
  bool Enabled);

public sealed record RuleFinding(
  string RuleName,
  string Category,
  string Message,
  Severity Severity,
  double Score);

public sealed record AnalysisResult(
  IReadOnlyList<FirewallRule> Rules,
  IReadOnlyList<RuleFinding> Findings,
  string Summary);

public interface IRuleAnalyzer
{
  AnalysisResult Analyze(IEnumerable<FirewallRule> rules);
}
