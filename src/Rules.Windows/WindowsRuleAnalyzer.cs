using Rules.Core;

namespace Rules.Windows;

public sealed class WindowsRuleAnalyzer : IRuleAnalyzer
{
  public AnalysisResult Analyze(IEnumerable<FirewallRule> rules)
  {
    var all = rules.Where(r => r.Enabled).ToList();
    var findings = new List<RuleFinding>();

    findings.AddRange(FindDuplicates(all));
    findings.AddRange(FindOverlyBroad(all));
    findings.AddRange(FindShadowed(all));

    var summary = $"Analyzed {all.Count} enabled rules and found {findings.Count} issues.";
    return new AnalysisResult(all, findings, summary);
  }

  private static IEnumerable<RuleFinding> FindDuplicates(IReadOnlyList<FirewallRule> rules)
  {
    return rules
      .GroupBy(r => $"{r.Direction}|{r.Action}|{r.Protocol}|{r.LocalAddress}|{r.RemoteAddress}|{r.LocalPort}|{r.RemotePort}", StringComparer.OrdinalIgnoreCase)
      .Where(g => g.Count() > 1)
      .SelectMany(g => g.Select(r => new RuleFinding(
        r.Name,
        "Duplicate",
        "Rule duplicates another enabled rule.",
        Severity.Medium,
        60)));
  }

  private static IEnumerable<RuleFinding> FindOverlyBroad(IReadOnlyList<FirewallRule> rules)
  {
    foreach (var rule in rules)
    {
      var isAnyAny = IsAny(rule.LocalAddress) && IsAny(rule.RemoteAddress) && IsAny(rule.LocalPort) && IsAny(rule.RemotePort);
      var hugeRange = rule.LocalPort.Contains('-') || rule.RemotePort.Contains('-');

      if (isAnyAny || hugeRange)
      {
        yield return new RuleFinding(
          rule.Name,
          "OverlyBroad",
          "Rule scope is broad (Any/Any or large port range).",
          Severity.High,
          85);
      }
    }
  }

  private static IEnumerable<RuleFinding> FindShadowed(IReadOnlyList<FirewallRule> rules)
  {
    var ordered = rules.ToList();
    for (var i = 0; i < ordered.Count; i++)
    {
      for (var j = i + 1; j < ordered.Count; j++)
      {
        if (Masks(ordered[i], ordered[j]))
        {
          yield return new RuleFinding(
            ordered[j].Name,
            "Shadowed",
            $"Rule is likely shadowed by earlier broader rule '{ordered[i].Name}'.",
            Severity.Medium,
            65);
        }
      }
    }
  }

  private static bool Masks(FirewallRule broad, FirewallRule narrow)
  {
    return string.Equals(broad.Direction, narrow.Direction, StringComparison.OrdinalIgnoreCase)
      && string.Equals(broad.Action, narrow.Action, StringComparison.OrdinalIgnoreCase)
      && (IsAny(broad.Protocol) || string.Equals(broad.Protocol, narrow.Protocol, StringComparison.OrdinalIgnoreCase))
      && (IsAny(broad.LocalAddress) || string.Equals(broad.LocalAddress, narrow.LocalAddress, StringComparison.OrdinalIgnoreCase))
      && (IsAny(broad.RemoteAddress) || string.Equals(broad.RemoteAddress, narrow.RemoteAddress, StringComparison.OrdinalIgnoreCase));
  }

  private static bool IsAny(string value)
  {
    var v = value.Trim();
    return v == "*" || v.Equals("Any", StringComparison.OrdinalIgnoreCase) || v == "0.0.0.0/0";
  }
}
