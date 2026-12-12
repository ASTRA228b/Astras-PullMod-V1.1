using static Astras_PullMod.Stuff.Enums;

namespace Astras_PullMod.Core.Preset;

public static class DefaultPresets
{
    public static PresetData[] Presets =
    {
        new()
        {
            Name = "Classic V1",
            Method = PullMode.Classic
        },

        new()
        {
            Name = "Smooth",
            Method = PullMode.Smooth
        },

        new()
        {
            Name = "Dynamic",
            Method = PullMode.Dynamic
        }
    };

    public static void INIT()
    {
        foreach (PresetData H in Presets)
        {
            PresetHelpers.Presets.RemoveAll(x => string.Equals(x.Name, H.Name, StringComparison.OrdinalIgnoreCase));
            PresetHelpers.Presets.Add(H);
        }
        PresetHelpers.RefreshNames();
    }

    public static bool Contains(string Name)
    {
        return Presets.Any(x => string.Equals(x.Name, Name, StringComparison.OrdinalIgnoreCase));
    }
}
