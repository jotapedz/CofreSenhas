using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace CofreSenhas;

public sealed class PasswordVaultStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    private readonly string _vaultPath;

    public PasswordVaultStore()
    {
        var appFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "CofreSenhas");

        Directory.CreateDirectory(appFolder);
        _vaultPath = Path.Combine(appFolder, "vault.dat");
    }

    public List<PasswordEntry> Load()
    {
        if (!File.Exists(_vaultPath))
        {
            return [];
        }

        var encryptedBytes = File.ReadAllBytes(_vaultPath);
        if (encryptedBytes.Length == 0)
        {
            return [];
        }

        var jsonBytes = ProtectedData.Unprotect(encryptedBytes, null, DataProtectionScope.CurrentUser);
        return JsonSerializer.Deserialize<List<PasswordEntry>>(jsonBytes) ?? [];
    }

    public void Save(IEnumerable<PasswordEntry> entries)
    {
        var orderedEntries = entries
            .OrderBy(item => item.Service, StringComparer.CurrentCultureIgnoreCase)
            .ThenBy(item => item.Username, StringComparer.CurrentCultureIgnoreCase)
            .ToList();

        var json = JsonSerializer.Serialize(orderedEntries, JsonOptions);
        var jsonBytes = Encoding.UTF8.GetBytes(json);
        var encryptedBytes = ProtectedData.Protect(jsonBytes, null, DataProtectionScope.CurrentUser);
        File.WriteAllBytes(_vaultPath, encryptedBytes);
    }
}
