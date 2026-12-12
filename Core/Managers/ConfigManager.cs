using UnityEngine;
using Astras_PullMod.Core.Preset;
using static Astras_PullMod.Stuff.Variables;

namespace Astras_PullMod.Core.Managers;

public static class ConfigManager
{
    [Serializable]
    public class ConfigData
    {
        public float Scale = 1f;
        public float WindowX = 155f;
        public float WindowY = 155f;
        public bool ShowFPS = false;
        public bool ShowSubtext = true;
        public int MenuKey = 112;
        public PresetData Settings = new();
    }
    public static ConfigData Config = new();

    public static void INIT()
    {
        Apply();
    }

    public static void SetWindow(Rect H)
    {
        Config.WindowX = H.x;
        Config.WindowY = H.y;
    }

    public static void Apply()
    {
        Config.Scale = PresetHelpers.Range(Config.Scale, .75f, 1.5f, 1f);
        Config.WindowX = PresetHelpers.Range(Config.WindowX, 0f, 10000f, 155f);
        Config.WindowY = PresetHelpers.Range(Config.WindowY, 0f, 10000f, 155f);
        Config.Settings ??= new();
        PresetHelpers.Apply(Config.Settings);
        GUIScale = Config.Scale;
    }

    public static string Save()
    {
        Config.Scale = GUIScale;
        Config.Settings = PresetHelpers.Create(PresetHelpers.CurrentPreset);
        return JsonUtility.ToJson(Config, true);
    }

    public static void Load(string Json)
    {
        if (string.IsNullOrEmpty(Json)) return;
        Config = JsonUtility.FromJson<ConfigData>(Json) ?? throw new FormatException("Invalid configuration data.");
        Apply();
    }

    public static void Reset()
    {
        Config = new();
        Apply();
    }
}
