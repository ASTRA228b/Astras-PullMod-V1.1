using static Astras_PullMod.Stuff.Enums;

namespace Astras_PullMod.Core.Preset;

[Serializable]
public class PresetData
{
    public string Name = "Custom";

    public float PullPower = 0.025f;
    public float UpHillPull = 0.020f;
    public bool PullEnabled;
    public bool OGSlider;
    public float LegacyPower = 0.025f;
    public float Momentum = 0.001f;
    public float MaxPull = 0.070f;
    public float ExtraPower = 1f;
    public float Smoothing = 12f;
    public float ReleaseWindow = 0.10f;
    public float TouchLinger = 0.06f;

    public float Speed = 8.5f;
    public float Multiplier = 1.5f;

    public bool SpeedEnabled;
    public bool SpeedOnlyWithPull;
    public bool ClampVelocity = true;

    public float MaxVelocity = 15f;

    public int InputIndex;

    public PullMode Method = PullMode.Classic;
    public HandMode Hand = HandMode.Both;
    public ActivationMode Activation = ActivationMode.Release;
}
