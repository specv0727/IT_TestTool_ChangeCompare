using Actions.Core;

namespace Actions.Windows;

public sealed class WindowsActionProvider : IActionProvider
{
  public IReadOnlyList<RepairAction> GetAvailableActions()
  {
    var sccmPath = @"C:\Windows\CCM\ccmrepair.exe";

    return new List<RepairAction>
    {
      new("gpupdate", "Refresh Group Policy", "Runs gpupdate /force", "gpupdate /force", true, true),
      new("flushdns", "Flush DNS", "Runs ipconfig /flushdns", "ipconfig /flushdns", true, true),
      new("winsock", "Reset Winsock", "Runs netsh winsock reset", "netsh winsock reset", true, true),
      new("wu-restart", "Restart WU Services", "Restart BITS and wuauserv", "sc stop bits && sc stop wuauserv && sc start bits && sc start wuauserv", true, true),
      new("sccm-repair", "SCCM Repair", "Runs ccmrepair.exe if present", sccmPath, true, File.Exists(sccmPath))
    };
  }
}
