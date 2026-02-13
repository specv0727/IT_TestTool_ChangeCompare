using System.Globalization;
using Rules.Core;

namespace Rules.Windows;

public static class WindowsFirewallCsvParser
{
  public static IReadOnlyList<FirewallRule> Parse(string csvText)
  {
    var lines = csvText.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
    if (lines.Length <= 1)
    {
      return [];
    }

    var headers = lines[0].Split(',').Select(h => h.Trim()).ToArray();
    var idx = ToIndex(headers);
    var list = new List<FirewallRule>();

    foreach (var line in lines.Skip(1))
    {
      var cells = line.Split(',').Select(c => c.Trim().Trim('"')).ToArray();
      string Get(string key) => idx.TryGetValue(key, out var i) && i < cells.Length ? cells[i] : string.Empty;

      var enabled = string.Equals(Get("Enabled"), "True", StringComparison.OrdinalIgnoreCase)
        || string.Equals(Get("Enabled"), "Yes", StringComparison.OrdinalIgnoreCase);

      list.Add(new FirewallRule(
        Name: Get("Name"),
        Direction: Get("Direction"),
        Action: Get("Action"),
        Protocol: Get("Protocol"),
        LocalAddress: Get("LocalAddress"),
        RemoteAddress: Get("RemoteAddress"),
        LocalPort: Get("LocalPort"),
        RemotePort: Get("RemotePort"),
        Enabled: enabled));
    }

    return list;
  }

  private static Dictionary<string, int> ToIndex(string[] headers)
  {
    var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
    for (var i = 0; i < headers.Length; i++)
    {
      map[headers[i]] = i;
    }

    return map;
  }
}
