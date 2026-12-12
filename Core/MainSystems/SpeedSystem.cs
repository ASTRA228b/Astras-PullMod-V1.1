using Astras_PullMod.Core.Preset;
using GorillaLocomotion;
using static Astras_PullMod.Stuff.Variables;

namespace Astras_PullMod.Core.MainSystems;

public static class SpeedSystem
{
    public struct PreviewData
    {
        public bool Enabled, OnlyWithPull;
        public float MaxJumpSpeed, JumpMultiplier;
    }

    public static PreviewData Preview(PresetData H)
    {
        return new PreviewData { Enabled = H.SpeedEnabled, OnlyWithPull = H.SpeedOnlyWithPull, MaxJumpSpeed = H.Speed, JumpMultiplier = H.Multiplier };
    }

    public static void FixedUpdate()
    {
        GTPlayer CurrentPlayer = GTPlayer.Instance;
        if (!SpeedEnabled || (SpeedOnlyWithPull && (!PullEnabled || OGSlider)) || CurrentPlayer == null) return;

        CurrentPlayer.maxJumpSpeed = SpeedValue;
        CurrentPlayer.jumpMultiplier = Multiplier;
    }

    public static void Normal()
    {
        SpeedValue = 6.5f;
        Multiplier = 1.1f;
    }

    public static void Boost()
    {
        SpeedValue = 8.5f;
        Multiplier = 1.5f;
    }

    public static void Strong()
    {
        SpeedValue = 10f;
        Multiplier = 1.8f;
    }

}
