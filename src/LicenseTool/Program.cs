using System.Text.Json;
using Licensing;

if (args.Length < 5)
{
  Console.WriteLine("Usage: LicenseTool <name> <email> <plan> <expiry-utc> <out-file>");
  return;
}

var doc = new LicenseDocument(
  args[0],
  args[1],
  args[2],
  DateTimeOffset.Parse(args[3]),
  $"{args[0]}|{args[1]}|{args[2]}|{args[3]}",
  Convert.ToBase64String(Guid.NewGuid().ToByteArray()));

await File.WriteAllTextAsync(args[4], JsonSerializer.Serialize(doc, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine($"Wrote scaffold license to {args[4]}");
