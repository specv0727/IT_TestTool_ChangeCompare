using Actions.Core;

namespace Actions.Mac;

public sealed class MacActionProvider : IActionProvider
{
  public IReadOnlyList<RepairAction> GetAvailableActions() =>
  [
    new("flushdns-mac", "Flush DNS Cache", "Flushes mDNS cache", "sudo dscacheutil -flushcache && sudo killall -HUP mDNSResponder", true, OperatingSystem.IsMacOS())
  ];
}
