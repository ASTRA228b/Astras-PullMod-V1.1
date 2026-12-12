using UnityEngine;
using Astras_PullMod.Core.Preset;
using static Astras_PullMod.Stuff.Enums;

namespace Astras_PullMod.Core.MainSystems;

public static class PullMethods
{
    public static readonly PullMode[] Modes = { PullMode.Classic, PullMode.Stable, PullMode.Dynamic, PullMode.Smooth, PullMode.Elastic, PullMode.Directional, PullMode.Curve };
    public static readonly string[] Names = { "Classic", "Stable", "Dynamic", "Smooth", "Elastic", "Directional", "Curve" };

    public struct MethodState
    {
        public Vector3 LastPull;
        public bool Initialized;
    }

    public static string Preview(PullMode Method)
    {
        return Method switch
        {
            PullMode.Classic => "Original V1 release pull.",
            PullMode.Stable => "Classic pull with limits.",
            PullMode.Dynamic => "More speed, stronger pull.",
            PullMode.Smooth => "Gradual pull response.",
            PullMode.Elastic => "Sine-based speed response.",
            PullMode.Directional => "Stronger when moving forward.",
            PullMode.Curve => "Quadratic speed response.",
            _ => "Select a method."
        };
    }

    public static Vector3 Run(PresetData Settings, Vector3 Velocity, Vector3 Forward, float DeltaTime, ref MethodState State)
    {
        if (Settings.OGSlider)
        {
            State = default;
            return LegacyPreview(Settings.LegacyPower, Velocity);
        }
        if (Settings.Method != PullMode.Smooth) State = default;
        return Settings.Method switch
        {
            PullMode.Classic => Classic(Settings, Velocity),
            PullMode.Stable => Stable(Settings, Velocity),
            PullMode.Default => Stable(Settings, Velocity),
            PullMode.Dynamic => Dynamic(Settings, Velocity),
            PullMode.Smooth => Smooth(Settings, Velocity, DeltaTime, ref State),
            PullMode.Elastic => Elastic(Settings, Velocity),
            PullMode.Directional => Directional(Settings, Velocity, Forward),
            PullMode.Curve => Curve(Settings, Velocity),
            _ => Vector3.zero
        };
    }

    public static Vector3 Classic(PresetData Settings, Vector3 Velocity)
    {
        return AxisPull(Velocity, Settings.PullPower, Settings.UpHillPull);
    }

    public static Vector3 Stable(PresetData Settings, Vector3 Velocity)
    {
        Velocity = SourceVelocity(Settings, Velocity);
        return LimitPull(Settings, AxisPull(Velocity, Settings.PullPower, Settings.UpHillPull));
    }

    public static Vector3 Dynamic(PresetData Settings, Vector3 Velocity)
    {
        Velocity = SourceVelocity(Settings, Velocity);
        float Power = Mathf.Clamp(Settings.PullPower + Velocity.magnitude * Settings.Momentum, Settings.PullPower, Settings.PullPower * 8f);
        float Boost = Mathf.Lerp(.85f, 1.5f, NormalizedSpeed(Settings, Velocity));
        return LimitPull(Settings, AxisPull(Velocity, Power, Settings.UpHillPull) * Boost);
    }

    public static Vector3 Smooth(PresetData Settings, Vector3 Velocity, float DeltaTime, ref MethodState State)
    {
        if (DeltaTime <= 0f || float.IsNaN(DeltaTime) || float.IsInfinity(DeltaTime))
            return State.Initialized ? State.LastPull : Vector3.zero;
        if (!State.Initialized)
        {
            State.LastPull = Vector3.zero;
            State.Initialized = true;
        }
        Vector3 Target = Stable(Settings, Velocity);
        float Response = 1f - Mathf.Exp(-Mathf.Max(0f, Settings.Smoothing) * DeltaTime);
        State.LastPull = LimitPull(Settings, Vector3.Lerp(State.LastPull, Target, Response));
        return State.LastPull;
    }

    public static Vector3 Elastic(PresetData Settings, Vector3 Velocity)
    {
        Velocity = SourceVelocity(Settings, Velocity);
        float Response = Mathf.Sin(NormalizedSpeed(Settings, Velocity) * Mathf.PI * .5f);
        float Power = Mathf.Lerp(Settings.PullPower * .25f, Settings.PullPower * Settings.ExtraPower, Response);
        return LimitPull(Settings, AxisPull(Velocity, Power, Settings.UpHillPull));
    }

    public static Vector3 Directional(PresetData Settings, Vector3 Velocity, Vector3 Forward)
    {
        Velocity = SourceVelocity(Settings, Velocity);
        if (Forward.sqrMagnitude < .000001f) return Stable(Settings, Velocity);
        float Alignment = Mathf.Clamp01(Vector3.Dot(Velocity.normalized, Forward.normalized));
        float Power = Settings.PullPower * Mathf.Lerp(.5f, Settings.ExtraPower, Alignment);
        return LimitPull(Settings, AxisPull(Velocity, Power, Settings.UpHillPull));
    }

    public static Vector3 Curve(PresetData Settings, Vector3 Velocity)
    {
        Velocity = SourceVelocity(Settings, Velocity);
        float Speed = NormalizedSpeed(Settings, Velocity);
        float Power = Mathf.Lerp(Settings.PullPower * .25f, Settings.PullPower * Settings.ExtraPower, Speed * Speed);
        return LimitPull(Settings, AxisPull(Velocity, Power, Settings.UpHillPull));
    }

    private static Vector3 SourceVelocity(PresetData Settings, Vector3 Velocity)
    {
        return Settings.ClampVelocity ? Vector3.ClampMagnitude(Velocity, Mathf.Max(0f, Settings.MaxVelocity)) : Velocity;
    }

    private static Vector3 AxisPull(Vector3 Velocity, float Power, float UpHillPower)
    {
        return new Vector3(Velocity.x * Power, Velocity.y * UpHillPower, Velocity.z * Power);
    }

    private static Vector3 LimitPull(PresetData Settings, Vector3 Pull)
    {
        return Vector3.ClampMagnitude(Pull, Mathf.Max(0f, Settings.MaxPull));
    }

    private static float NormalizedSpeed(PresetData Settings, Vector3 Velocity)
    {
        return Mathf.Clamp01(Velocity.magnitude / Mathf.Max(Settings.MaxVelocity, .01f));
    }

    public static Vector3 LegacyPreview(float Power, Vector3 Velocity)
    {
        return Velocity * PresetHelpers.Range(Power, .001f, 5f, .025f);
    }
}
