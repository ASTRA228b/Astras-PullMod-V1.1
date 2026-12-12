using BepInEx;
using UnityEngine;

namespace Astras_PullMod.Core.Managers;

public static class FileManager
{
    public static string ROOT => Path.Combine(Paths.GameRootPath, "Astra's PullMod V1.1");
    public static string Presets => Path.Combine(ROOT, "Presets");
    public static string Config => Path.Combine(ROOT, "Config.json");

    public static void INIT()
    {
        if (!Directory.Exists(ROOT)) Directory.CreateDirectory(ROOT);
        if (!Directory.Exists(Presets)) Directory.CreateDirectory(Presets);
    }

    public static bool Save(string Path, string Data)
    {
        try
        {
            string? H = System.IO.Path.GetDirectoryName(Path);
            if (!string.IsNullOrEmpty(H)) Directory.CreateDirectory(H);
            File.WriteAllText(Path, Data);
            return true;
        }
        catch (Exception E)
        {
            Debug.LogError(E);
            return false;
        }
    }

    public static string Load(string Path)
    {
        try
        {
            return File.Exists(Path) ? File.ReadAllText(Path) : "";
        }
        catch (Exception E)
        {
            Debug.LogError(E);
            throw;
        }
    }

    public static bool SaveJSON<T>(string Path, T H)
    {
        return Save(Path, JsonUtility.ToJson(H, true));
    }

    public static T? LoadJSON<T>(string Path) where T : class
    {
        try
        {
            string H = Load(Path);
            if (string.IsNullOrEmpty(H)) return null;
            return JsonUtility.FromJson<T>(H);
        }
        catch (Exception E)
        {
            Debug.LogError(E);
            return null;
        }
    }

    public static bool Delete(string Path)
    {
        try
        {
            if (File.Exists(Path)) File.Delete(Path);
            return true;
        }
        catch (Exception E)
        {
            Debug.LogError(E);
            return false;
        }
    }

    public static string[] GetFiles(string Path, string Type = "*.json")
    {
        return Directory.Exists(Path) ? Directory.GetFiles(Path, Type) : Array.Empty<string>();
    }
}
