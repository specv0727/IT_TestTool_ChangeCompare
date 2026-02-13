using Rules.Core;

namespace Rules.Mac;

public static class PfctlParser
{
  public static IReadOnlyList<FirewallRule> ParseRules(string text)
  {
    var rules = new List<FirewallRule>();
    foreach (var line in text.Split('\n', StringSplitOptions.RemoveEmptyEntries))
    {
      var t = line.Trim();
      if (t.Length == 0 || t.StartsWith('#'))
      {
        continue;
      }

      rules.Add(new FirewallRule(
        Name: $"pf:{rules.Count + 1}",
        Direction: t.Contains(" in ") ? "In" : "Out",
        Action: t.StartsWith("block", StringComparison.OrdinalIgnoreCase) ? "Block" : "Pass",
        Protocol: t.Contains(" proto ") ? "Specific" : "Any",
        LocalAddress: "Any",
        RemoteAddress: t.Contains(" from any ", StringComparison.OrdinalIgnoreCase) ? "Any" : "Specific",
        LocalPort: "Any",
        RemotePort: "Any",
        Enabled: true));
    }

    return rules;
  }
}
