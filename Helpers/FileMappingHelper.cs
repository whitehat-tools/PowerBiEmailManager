using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace PowerBiEmailManager.Helpers
{
    /// <summary>
    /// Thread-safe helper for storing and retrieving per-notepad-file and per-email dashboard file paths on disk.
    /// Storage location: EdgeUserData/FileMappings.json (100% Portable Mode).
    /// Supports scoping per notepad file so the same email ID in different files can have different dashboard paths.
    /// </summary>
    public static class FileMappingHelper
    {
        private static readonly string StoragePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "EdgeUserData", "FileMappings.json");
        private static readonly object LockObj = new();

        public static string? GetSavedFilePath(string email, string? notepadFilePath = null)
        {
            if (string.IsNullOrWhiteSpace(email)) return null;
            lock (LockObj)
            {
                try
                {
                    if (File.Exists(StoragePath))
                    {
                        string json = File.ReadAllText(StoragePath);
                        var map = JsonSerializer.Deserialize<Dictionary<string, string>>(json);
                        if (map != null)
                        {
                            // 1. Try notepad-file-scoped key first: "notepadFilePath|email"
                            if (!string.IsNullOrEmpty(notepadFilePath))
                            {
                                string scopedKey = $"{notepadFilePath.Trim().ToLowerInvariant()}|{email.Trim().ToLowerInvariant()}";
                                if (map.TryGetValue(scopedKey, out string? scopedPath) && File.Exists(scopedPath))
                                {
                                    return scopedPath;
                                }
                            }

                            // 2. Fallback to email key
                            if (map.TryGetValue(email.Trim(), out string? globalPath) && File.Exists(globalPath))
                            {
                                return globalPath;
                            }
                        }
                    }
                }
                catch { }
            }
            return null;
        }

        public static void SaveFilePath(string email, string filePath, string? notepadFilePath = null)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(filePath)) return;
            lock (LockObj)
            {
                try
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(StoragePath)!);
                    Dictionary<string, string> map = new(StringComparer.OrdinalIgnoreCase);

                    if (File.Exists(StoragePath))
                    {
                        string json = File.ReadAllText(StoragePath);
                        var existing = JsonSerializer.Deserialize<Dictionary<string, string>>(json);
                        if (existing != null) map = existing;
                    }

                    if (!string.IsNullOrEmpty(notepadFilePath))
                    {
                        string scopedKey = $"{notepadFilePath.Trim().ToLowerInvariant()}|{email.Trim().ToLowerInvariant()}";
                        map[scopedKey] = filePath.Trim();
                    }
                    
                    // Also update basic email key for quick lookup
                    map[email.Trim()] = filePath.Trim();

                    string updatedJson = JsonSerializer.Serialize(map, new JsonSerializerOptions { WriteIndented = true });
                    File.WriteAllText(StoragePath, updatedJson);
                }
                catch { }
            }
        }
    }
}
