using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Licensing;
using System.Reflection;
using System.Text.Json;

namespace DesktopApp.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
  [ObservableProperty] private string licensePath = "license.json";
  [ObservableProperty] private string updateSource = "assets/version.json";
  [ObservableProperty] private string status = "Ready.";

  [RelayCommand]
  private void ValidateLicense()
  {
    if (!File.Exists(LicensePath))
    {
      Status = "License file not found.";
      return;
    }

    var validator = new LicenseValidator();
    var ok = validator.TryValidate(File.ReadAllText(LicensePath), out _, out var message);
    Status = ok ? $"Pro: {message}" : $"Invalid: {message}";
  }

  [RelayCommand]
  private async Task CheckForUpdates()
  {
    try
    {
      var content = UpdateSource.StartsWith("http", StringComparison.OrdinalIgnoreCase)
        ? await new HttpClient().GetStringAsync(UpdateSource)
        : await File.ReadAllTextAsync(UpdateSource);

      var payload = JsonSerializer.Deserialize<VersionPayload>(content);
      var current = Assembly.GetExecutingAssembly().GetName().Version ?? new Version(1, 0, 0);

      if (payload is null)
      {
        Status = "Invalid version payload.";
      }
      else
      {
        var latest = Version.Parse(payload.Version);
        Status = latest > current
          ? $"Update available: {payload.Version} -> {payload.ReleaseUrl}"
          : $"Up to date ({current}).";
      }
    }
    catch (Exception ex)
    {
      Status = $"Update check failed: {ex.Message}";
    }
  }

  private sealed record VersionPayload(string Version, string ReleaseUrl);
}
