using UnityEngine;

namespace Astras_PullMod.Core.GUIHelpers;

public static class MenuHelper
{
    private static Dictionary<string, bool> dropdownStates = new Dictionary<string, bool>();
    private static Dictionary<string, bool> dropdownLayout = new Dictionary<string, bool>();

    public static int Dropdown(string id, string[] options, int selectedIndex, params GUILayoutOption[] layout)
    {
        if (options.Length == 0) return -1;
        selectedIndex = Mathf.Clamp(selectedIndex, 0, options.Length - 1);
        if (!dropdownStates.ContainsKey(id)) dropdownStates[id] = false;
        if (Event.current.type == EventType.Layout || !dropdownLayout.ContainsKey(id)) dropdownLayout[id] = dropdownStates[id];
        if (GUILayout.Button(options[selectedIndex], GlobalStyles.DropdownButton, layout))
        {
            dropdownStates[id] = !dropdownStates[id];
        }
        if (dropdownLayout[id])
        {
            GUILayout.BeginVertical(GlobalStyles.BoxStyle);
            for (int i = 0; i < options.Length; i++)
            {
                if (GUILayout.Button(options[i], GlobalStyles.DropdownOption))
                {
                    selectedIndex = i;
                    dropdownStates[id] = false;
                }
            }
            GUILayout.EndVertical();
        }
        return selectedIndex;
    }

    public static bool DropdownOpen(string id)
    {
        return dropdownLayout.TryGetValue(id, out bool H) && H;
    }

    public static int LDropdown(string Name, string id, string[] Options, int Index)
    {
        GUILayout.BeginHorizontal();
        GUILayout.Label(Name, GlobalStyles.FooterStyle, GUILayout.Width(68), GUILayout.Height(28));
        GUILayout.Space(6f);
        GUILayout.BeginVertical();
        Index = Dropdown(id, Options, Index);
        GUILayout.EndVertical();
        GUILayout.EndHorizontal();
        return Index;
    }

    public static void CloseDropdowns()
    {
        dropdownStates.Clear();
    }

    public static float LSlider(string Name, float Value, float Min, float Max, string Format = "F3")
    {
        Subtext(Name + ": " + Value.ToString(Format));
        return Slider(Value, Min, Max);
    }

    public static bool SButton(string Name, bool Selected, params GUILayoutOption[] layout)
    {
        return GUILayout.Button(Name, Selected ? GlobalStyles.SelectedButton : GlobalStyles.Buttonss, layout);
    }

    public static void Subtext(string H)
    {
        GUILayout.Label(H, GlobalStyles.SubtextStyle);
    }

    public static void Title(string H)
    {
        GUILayout.Label(H, GlobalStyles.TitleStyle);
    }

    public static bool Button(string H, params GUILayoutOption[] layout)
    {
        return GUILayout.Button(H, GlobalStyles.Buttonss, layout);
    }

    public static bool Toggle(string H, bool Enabled, params GUILayoutOption[] layout)
    {
        if (GUILayout.Button(H + (Enabled ? " [ON]" : " [OFF]"), Enabled ? GlobalStyles.SelectedButton : GlobalStyles.Buttonss, layout))
        {
            Enabled = !Enabled;
        }
        return Enabled;
    }

    public static float Slider(float Value, float Min, float Max)
    {
        Rect Track = GUILayoutUtility.GetRect(0, 20, GUILayout.ExpandWidth(true));
        Track.y += 6;
        Track.height = 8;
        if (GlobalStyles.SliderTrack != null) GUI.DrawTexture(Track, GlobalStyles.SliderTrack);
        return GUI.HorizontalSlider(Track, Value, Min, Max, GlobalStyles.SliderStyle, GlobalStyles.SliderThumbStyle);
    }

    public static void Line(float HH = 1f)
    {
        Rect H = GUILayoutUtility.GetRect(0, HH, GUILayout.ExpandWidth(true));
        if (GlobalStyles.LineTex != null) GUI.DrawTexture(H, GlobalStyles.LineTex);
    }

    public static float OGSlider(float Value, bool OG)
    {
        return Slider(Value, 0.001f, OG ? 5f : 0.2f);
    }

    public static void Header(string Name, string Sub = "")
    {
        Rect Header = GUILayoutUtility.GetRect(0, 32, GUILayout.ExpandWidth(true));
        float TitleX = Header.x;
        if (GlobalStyles.Logo != null)
        {
            GUI.DrawTexture(new Rect(Header.x, Header.y + 2, 28, 28), GlobalStyles.Logo, ScaleMode.ScaleToFit);
            TitleX += 36;
        }
        GUI.Label(new Rect(TitleX, Header.y, Header.xMax - TitleX, Header.height), Name, GlobalStyles.TitleStyle);
        if (!string.IsNullOrEmpty(Sub)) Subtext(Sub);
        GUILayout.Space(5f);
        Line();
        GUILayout.Space(5f);
    }
}
