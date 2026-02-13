using System.Text.RegularExpressions;
using Rules.Core;

namespace Rules.Linux;

public static class UfwParser
{
  public static IReadOnlyList<FirewallRule> ParseStatusNumbered(string text)
  {
    var list = new List<FirewallRule>();
    foreach (var line in text.Split('\n', StringSplitOptions.RemoveEmptyEntries))
    {
      var t = line.Trim();
      if (!t.StartsWith('['))
      {
        continue;
      }

      list.Add(new FirewallRule(
        Name: t,
        Direction: "In",
        Action: t.Contains("DENY", StringComparison.OrdinalIgnoreCase) ? "Block" : "Allow",
        Protocol: "Any",
        LocalAddress: "Any",
        RemoteAddress: "Any",
        LocalPort: "Any",
        RemotePort: "Any",
        Enabled: true));
    }

    return list;
  }

  public static int ParseBlockedCount(string logText)
  {
    var rx = new Regex("UFW BLOCK", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    return logText.Split('\n').Count(line => rx.IsMatch(line));
  }
}
