using static Astras_PullMod.Stuff.Enums;

namespace Astras_PullMod.Stuff;

public static class Variables
{
    public static bool PullEnabled = false;
    public static bool SpeedEnabled = false;
    public static bool SpeedOnlyWithPull = false;

    public static float PullPower = 0.025f;
    public static float UpHillPull = 0.020f;

    public static float SpeedValue = 8.5f;
    public static float Multiplier = 1.5f;
   
    public static float GUIScale = 1f;
    public static float Momentum = 0.001f;
    public static float MaxPull = 0.070f;
    public static float ExtraPower = 1f;

    public static bool OGSlider = false;
    public static float LegacyPower = 0.025f;
    public static float Smoothing = 12f;
    public static float ReleaseWindow = 0.10f;
    public static float TouchLinger = 0.06f;
    public static bool ClampVelocity = true;
    public static float MaxVelocity = 15f;

    public static PullMode CurrentMode = PullMode.Classic;
    public static HandMode CurrentHand = HandMode.Both;
    public static ActivationMode CurrentActivation = ActivationMode.Release;

    public static Category CurrentCategory = Category.Pull;
}
