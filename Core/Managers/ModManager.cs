using UnityEngine;
using Astras_PullMod.Core.Preset;
using Astras_PullMod.Core.GUIHelpers;
using Astras_PullMod.Core.MainSystems;
using static Astras_PullMod.Stuff.Variables;

namespace Astras_PullMod.Core.Managers;

public static class ModManager
{
    public static bool Loaded = false;
    public static string Status = "";
    public static int Revision { get; private set; }
    private static bool StylesLoaded, MeasuringGUI;
    private static string PresetPath => Path.Combine(FileManager.Presets, "Presets.json");

    public static void INIT()
    {
        if (Loaded) return;
        ConfigManager.INIT();
        DefaultPresets.INIT();
        try { FileManager.INIT(); }
        catch (Exception E) { Debug.LogError(E); Status = "Storage unavailable. Configuration remains usable."; }
        Loaded = true;
        Load();
    }

    public static void InitGUI()
    {
        if (StylesLoaded) return;
        GlobalStyles.INIT();
        GlobalStyles.Logo = Texturing.LoadImage("Astras_PullMod.Resources.ChudGPT.png");
        StylesLoaded = true;
    }

    public static void Update(bool Open = false)
    {
        if (Loaded && Open && ConfigManager.Config.ShowFPS) Performance.Update();
    }

    public static void FixedUpdate()
    {
        if (!Loaded) return;
        PullSystem.FixedUpdate();
        SpeedSystem.FixedUpdate();
    }

    public static void LateUpdate() { }

    public static void BeginGUI()
    {
        MeasuringGUI = ConfigManager.Config.ShowFPS;
        if (MeasuringGUI) Performance.Begin();
    }

    public static void EndGUI()
    {
        if (MeasuringGUI) Performance.End();
    }

    public static bool Save()
    {
        if (!Loaded) return false;
        bool ConfigSaved = FileManager.Save(FileManager.Config, ConfigManager.Save());
        bool PresetsSaved = FileManager.Save(PresetPath, PresetStorage.ToJson());
        Status = ConfigSaved && PresetsSaved ? "Saved" : "Save failed";
        return ConfigSaved && PresetsSaved;
    }

    public static void Load()
    {
        bool Success = true;
        try { ConfigManager.Load(FileManager.Load(FileManager.Config)); }
        catch (Exception E) { Debug.LogError(E); Success = false; }
        try { PresetStorage.FromJson(FileManager.Load(PresetPath)); }
        catch (Exception E) { Debug.LogError(E); Success = false; }
        DefaultPresets.INIT();
        Changed();
        Status = Success ? "Loaded" : "Load failed";
    }

    public static void Changed()
    {
        PullSystem.Reset();
        MenuHelper.CloseDropdowns();
        Revision++;
    }

    public static void ApplyPreset(int I)
    {
        PresetHelpers.ApplyIndex(I);
        Changed();
        Status = "Preset applied";
    }

    public static void SavePreset(string Name)
    {
        if (!PresetHelpers.Add(Name)) { Status = "Choose a custom name"; return; }
        Save();
    }

    public static void DeletePreset(string Name)
    {
        if (!PresetHelpers.Remove(Name)) { Status = "Select a custom preset"; return; }
        Save();
    }

    public static void Reset()
    {
        PresetHelpers.Apply(new PresetData());
        Changed();
        Status = "Movement reset";
    }

    public static void ResetGUI()
    {
        PresetData H = PresetHelpers.Create(PresetHelpers.CurrentPreset);
        ConfigManager.Reset();
        PresetHelpers.Apply(H);
        Changed();
        Status = "GUI reset";
    }

    public static void Shutdown()
    {
        if (!Loaded) return;
        Save();
        PullEnabled = SpeedEnabled = false;
        PullSystem.Reset();
        MenuHelper.CloseDropdowns();
        GlobalStyles.Shutdown();
        Performance.Reset();
        StylesLoaded = Loaded = false;
    }
}
