using System.Text;
using Rules.Core;

namespace Reporting;

public static class ChangePlanExporter
{
  public static string ToMarkdown(AnalysisResult result)
  {
    var sb = new StringBuilder();
    sb.AppendLine("# RuleSense Change Plan");
    sb.AppendLine();
    sb.AppendLine($"Summary: {result.Summary}");
    sb.AppendLine();
    sb.AppendLine("## Top Risks");
    foreach (var finding in result.Findings.Take(5))
    {
      sb.AppendLine($"- **{finding.Category}** ({finding.Severity}): {finding.Message} [{finding.RuleName}]");
    }

    sb.AppendLine();
    sb.AppendLine("## Implementation Steps");
    sb.AppendLine("1. Review duplicate and shadowed rules.");
    sb.AppendLine("2. Narrow broad allow rules.");
    sb.AppendLine("3. Re-export policy and re-run analysis.");

    sb.AppendLine();
    sb.AppendLine("## Rollback Steps");
    sb.AppendLine("1. Restore previous firewall policy export.");
    sb.AppendLine("2. Re-apply baseline GPO/policy.");

    sb.AppendLine();
    sb.AppendLine("## Validation Steps");
    sb.AppendLine("1. Confirm required traffic remains allowed.");
    sb.AppendLine("2. Confirm risky broad rules are removed.");

    return sb.ToString();
  }

  public static string ToHtml(AnalysisResult result)
  {
    var md = ToMarkdown(result).Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");
    return $"<html><head><meta charset='utf-8'><title>RuleSense Change Plan</title></head><body><pre>{md}</pre></body></html>";
  }
}
