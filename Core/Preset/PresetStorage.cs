using UnityEngine;

namespace Astras_PullMod.Core.Preset;

public static class PresetStorage
{
    [Serializable]
    private class Data
    {
        public List<PresetData> Presets = new();
    }

    public static string ToJson()
    {
        Data H = new()
        {
            Presets = PresetHelpers.Presets.Where(x => !DefaultPresets.Contains(x.Name)).ToList()
        };
        return JsonUtility.ToJson(H, true);
    }

    public static void FromJson(string Json)
    {
        Data? H = string.IsNullOrWhiteSpace(Json) ? new() : JsonUtility.FromJson<Data>(Json);
        if (H == null || H.Presets == null) throw new FormatException("Invalid preset data.");
        List<PresetData> Valid = new();
        foreach (PresetData P in H.Presets)
        {
            if (P == null || string.IsNullOrWhiteSpace(P.Name)) continue;
            P.Name = P.Name.Trim();
            if (P.Name.Length > 48 || DefaultPresets.Contains(P.Name) || Valid.Any(x => string.Equals(x.Name, P.Name, StringComparison.OrdinalIgnoreCase))) continue;
            PresetHelpers.Validate(P);
            Valid.Add(P);
        }
        PresetHelpers.Presets = Valid;
        DefaultPresets.INIT();
    }
}
