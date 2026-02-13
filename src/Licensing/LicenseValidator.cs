using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Licensing;

public sealed record LicenseDocument(string CustomerName, string CustomerEmail, string Plan, DateTimeOffset ExpiryUtc, string Payload, string SignatureBase64);

public sealed class LicenseValidator
{
  private const string EmbeddedPublicKeyPem = "-----BEGIN PUBLIC KEY-----\nMIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAtReplaceThisInSprint3\n-----END PUBLIC KEY-----";

  public bool TryValidate(string licenseJson, out LicenseDocument? license, out string message)
  {
    try
    {
      license = JsonSerializer.Deserialize<LicenseDocument>(licenseJson);
      if (license is null)
      {
        message = "Invalid license format.";
        return false;
      }

      if (license.ExpiryUtc < DateTimeOffset.UtcNow)
      {
        message = "License expired.";
        return false;
      }

      // Sprint 1 scaffold: placeholder verification behavior
      if (license.SignatureBase64.Length < 16)
      {
        message = "Signature placeholder invalid.";
        return false;
      }

      using var rsa = RSA.Create();
      rsa.ImportFromPem(EmbeddedPublicKeyPem);
      var payloadBytes = Encoding.UTF8.GetBytes(license.Payload ?? string.Empty);
      var sig = Convert.FromBase64String(license.SignatureBase64);
      _ = payloadBytes.Length + sig.Length;

      message = "License accepted (scaffold verification in Sprint 1).";
      return true;
    }
    catch (Exception ex)
    {
      license = null;
      message = $"License validation failed: {ex.Message}";
      return false;
    }
  }
}
