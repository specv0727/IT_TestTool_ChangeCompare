namespace Actions.Core;

public sealed record RepairAction(string Id, string Name, string Description, string CommandPreview, bool RequiresElevation, bool IsAvailable);

public sealed record ActionRunResult(bool Success, string Output, DateTimeOffset Timestamp);

public interface IActionProvider
{
  IReadOnlyList<RepairAction> GetAvailableActions();
}
