using UnityEngine;
using Astras_PullMod.Libraries.Input;
using Astras_PullMod.Core.MainSystems;
using static Astras_PullMod.Stuff.Enums;
using static Astras_PullMod.Stuff.Variables;

namespace Astras_PullMod.Core.Preset;

public static class PresetHelpers
{
    public static List<PresetData> Presets = new();
    public static string CurrentPreset = "Custom";
    public static string[] Names { get; private set; } = Array.Empty<string>();

    public static PresetData Create(string Name)
    {
        PresetData H = new() { Name = Name };
        Capture(H);
        return H;
    }

    public static void Capture(PresetData H)
    {
        H.PullPower = PullPower;
        H.UpHillPull = UpHillPull;
        H.PullEnabled = PullEnabled;
        H.OGSlider = OGSlider;
        H.LegacyPower = LegacyPower;
        H.Momentum = Momentum;
        H.MaxPull = MaxPull;
        H.ExtraPower = ExtraPower;
        H.Smoothing = Smoothing;
        H.ReleaseWindow = ReleaseWindow;
        H.TouchLinger = TouchLinger;
        H.Speed = SpeedValue;
        H.Multiplier = Multiplier;
        H.SpeedEnabled = SpeedEnabled;
        H.SpeedOnlyWithPull = SpeedOnlyWithPull;
        H.ClampVelocity = ClampVelocity;
        H.MaxVelocity = MaxVelocity;
        H.InputIndex = InputBase.SelectedIndex;
        H.Method = CurrentMode;
        H.Hand = CurrentHand;
        H.Activation = CurrentActivation;
    }

    public static void Apply(PresetData H)
    {
        if (H == null) return;
        Validate(H);
        PullPower = H.PullPower;
        UpHillPull = H.UpHillPull;
        PullEnabled = H.PullEnabled;
        OGSlider = H.OGSlider;
        LegacyPower = H.LegacyPower;
        Momentum = H.Momentum;
        MaxPull = H.MaxPull;
        ExtraPower = H.ExtraPower;
        Smoothing = H.Smoothing;
        ReleaseWindow = H.ReleaseWindow;
        TouchLinger = H.TouchLinger;
        SpeedValue = H.Speed;
        Multiplier = H.Multiplier;
        SpeedEnabled = H.SpeedEnabled;
        SpeedOnlyWithPull = H.SpeedOnlyWithPull;
        ClampVelocity = H.ClampVelocity;
        MaxVelocity = H.MaxVelocity;
        CurrentMode = H.Method;
        CurrentHand = H.Hand;
        CurrentActivation = H.Activation;
        InputBase.SelectedIndex = Mathf.Clamp(H.InputIndex, 0, InputBase.InputNames.Length - 1);
        CurrentPreset = H.Name;
        PullSystem.Reset();
    }

    public static bool Add(string Name)
    {
        Name = Name.Trim();
        if (Name.Length == 0 || Name.Length > 48 || DefaultPresets.Contains(Name)) return false;
        PresetData H = Create(Name);
        int I = Presets.FindIndex(x => string.Equals(x.Name, Name, StringComparison.OrdinalIgnoreCase));
        if (I >= 0) Presets[I] = H;
        else Presets.Add(H);
        CurrentPreset = Name;
        RefreshNames();
        return true;
    }

    public static bool Remove(string Name)
    {
        if (DefaultPresets.Contains(Name)) return false;
        bool Removed = Presets.RemoveAll(x => string.Equals(x.Name, Name, StringComparison.OrdinalIgnoreCase)) > 0;
        if (Removed && CurrentPreset == Name) CurrentPreset = "Custom";
        RefreshNames();
        return Removed;
    }

    public static string[] GetNames()
    {
        return Names;
    }

    public static void RefreshNames()
    {
        Names = Presets.Select(x => x.Name).ToArray();
    }

    public static float Range(float Value, float Min, float Max, float Fallback)
    {
        return float.IsNaN(Value) || float.IsInfinity(Value) ? Fallback : Mathf.Clamp(Value, Min, Max);
    }

    public static void Validate(PresetData H)
    {
        H.PullPower = Range(H.PullPower, .001f, .2f, .025f);
        H.UpHillPull = Range(H.UpHillPull, .001f, .1f, .020f);
        H.LegacyPower = Range(H.LegacyPower, .001f, 5f, .025f);
        H.Momentum = Range(H.Momentum, 0f, .05f, .001f);
        H.MaxPull = Range(H.MaxPull, .01f, 1f, .070f);
        H.ExtraPower = Range(H.ExtraPower, .1f, 10f, 1f);
        H.Smoothing = Range(H.Smoothing, 1f, 30f, 12f);
        H.ReleaseWindow = Range(H.ReleaseWindow, .01f, .5f, .10f);
        H.TouchLinger = Range(H.TouchLinger, 0f, .5f, .06f);
        H.Speed = Range(H.Speed, 0f, 30f, 8.5f);
        H.Multiplier = Range(H.Multiplier, .1f, 5f, 1.5f);
        H.MaxVelocity = Range(H.MaxVelocity, 1f, 150f, 15f);
        H.InputIndex = Mathf.Clamp(H.InputIndex, 0, InputBase.InputNames.Length - 1);
        if (!Enum.IsDefined(typeof(PullMode), H.Method) || H.Method == PullMode.Default) H.Method = PullMode.Stable;
        if (!Enum.IsDefined(typeof(HandMode), H.Hand)) H.Hand = HandMode.Both;
        if (!Enum.IsDefined(typeof(ActivationMode), H.Activation)) H.Activation = ActivationMode.Release;
    }

    public static void ApplyIndex(int I)
    {
        if (I < 0 || I >= Presets.Count) return;
        Apply(Presets[I]);
    }
}
