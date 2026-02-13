using Actions.Core;

namespace Actions.Linux;

public sealed class LinuxActionProvider : IActionProvider
{
  public IReadOnlyList<RepairAction> GetAvailableActions()
  {
    var path = "/usr/bin/resolvectl";
    return
    [
      new("flushdns-linux", "Flush DNS Cache", "Runs resolvectl flush-caches", "sudo resolvectl flush-caches", true, OperatingSystem.IsLinux() && File.Exists(path))
    ];
  }
}
