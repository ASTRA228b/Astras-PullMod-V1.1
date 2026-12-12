using UnityEngine;
using System.Diagnostics;

namespace Astras_PullMod.Core.GUIHelpers;

public static class Performance
{
    private static Stopwatch Stopwatch = new();
    public static float MS;
    public static float FPS;
    private static float LastUPD;
    private static string Info = "0 FPS | 0.000ms";

    public static void Begin()
    {
        Stopwatch.Restart();
    }
    public static void End()
    {
        Stopwatch.Stop();

        MS = (float)Stopwatch.Elapsed.TotalMilliseconds;
    }

    public static void Update()
    {
        if (Time.unscaledTime - LastUPD < .25f) return;
        FPS = 1f / Mathf.Max(Time.unscaledDeltaTime, .0001f);
        LastUPD = Time.unscaledTime;
        Info = $"{FPS:F0} FPS | {MS:F3}ms";
    }

    public static string GetInfo()
    {
        return Info;
    }

    public static void Reset()
    {
        Stopwatch.Reset();
        MS = FPS = LastUPD = 0f;
        Info = "0 FPS | 0.000ms";
    }
}
