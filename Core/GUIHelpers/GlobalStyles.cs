using UnityEngine;

namespace Astras_PullMod.Core.GUIHelpers;

public static class GlobalStyles
{
    public static GUIStyle? WindowStyle, Buttonss, SelectedButton, SliderStyle, SliderThumbStyle, SubtextStyle, TitleStyle, DropdownButton, DropdownOption, BoxStyle, EntryStyle, FooterStyle;
    public static Texture2D? Logo, LineTex, SliderTrack;
    public static GUISkin? ScrollSkin;
    private static Texture2D? Windowtex, Background, Hovertex, Pressedtex, SliderThumbtex, ScrollTrack;
    private static Color WindowColor = new Color32(8, 8, 8, 255);
    private static Color ButtonColor = new Color32(25, 25, 25, 255);
    private static Color PressedColor = new Color32(98, 98, 98, 255);
    private static Color TextColor = new Color32(243, 247, 252, 255);
    private static Color SubtextColor = new Color32(221, 221, 221, 255);
    private static Color OutlineColor = Color.white;
    public static void INIT()
    {
        if (WindowStyle != null) return;

        Windowtex = Texturing.MakeTextures(1, 1, WindowColor);
        Background = Texturing.ControlTexture(WindowColor, OutlineColor, true);
        Hovertex = Texturing.ControlTexture(ButtonColor, OutlineColor, true);
        Pressedtex = Texturing.ControlTexture(PressedColor, OutlineColor, true);

        SliderTrack = Texturing.MakeTextures(1, 1, Color.Lerp(ButtonColor, TextColor, .3f));
        SliderThumbtex = Texturing.MakeTextures(1, 1, OutlineColor);
        LineTex = Texturing.MakeTextures(1, 1, OutlineColor);
        ScrollTrack = Texturing.MakeTextures(1, 1, ButtonColor);

        WindowStyle = new GUIStyle(GUI.skin.window);
        WindowStyle.padding = new RectOffset(10, 10, 10, 10);
        WindowStyle.border = new RectOffset();
        WindowStyle.fontStyle = FontStyle.Normal;

        Buttonss = new GUIStyle(GUI.skin.button);
        Buttonss.fontSize = 13;
        Buttonss.fixedHeight = 28;
        Buttonss.border = new RectOffset(2, 2, 2, 2);
        Buttonss.margin = new RectOffset(0, 0, 2, 2);
        Buttonss.padding = new RectOffset(6, 6, 4, 4);

        ApplyBackground(WindowStyle, Windowtex);
        ApplyBackground(Buttonss, Background);

        Buttonss.hover.background = Hovertex;
        Buttonss.onHover.background = Hovertex;
        Buttonss.active.background = Pressedtex;
        Buttonss.onActive.background = Pressedtex;
        Buttonss.onNormal.background = Pressedtex;
        Buttonss.onFocused.background = Pressedtex;

        SelectedButton = new GUIStyle(Buttonss);
        ApplyBackground(SelectedButton, Pressedtex);
        SelectedButton.hover.background = Hovertex;

        EntryStyle = new GUIStyle(Buttonss);
        EntryStyle.alignment = TextAnchor.MiddleLeft;
        EntryStyle.richText = false;

        DropdownButton = new GUIStyle(Buttonss);
        DropdownButton.fontSize = 13;

        DropdownOption = new GUIStyle(Buttonss);
        DropdownOption.fontSize = 12;
        DropdownOption.fixedHeight = 24;

        BoxStyle = new GUIStyle(GUI.skin.box);
        ApplyBackground(BoxStyle, Windowtex);

        SubtextStyle = new GUIStyle(GUI.skin.label);
        SubtextStyle.fontSize = 12;
        SubtextStyle.normal.textColor = SubtextColor;
        SubtextStyle.wordWrap = true;

        FooterStyle = new GUIStyle(SubtextStyle);
        FooterStyle.alignment = TextAnchor.MiddleLeft;
        FooterStyle.wordWrap = false;
        FooterStyle.margin = new RectOffset();
        FooterStyle.padding = new RectOffset();

        TitleStyle = new GUIStyle(GUI.skin.label);
        TitleStyle.fontSize = 18;
        TitleStyle.alignment = TextAnchor.MiddleLeft;
        TitleStyle.margin = new RectOffset();
        TitleStyle.padding = new RectOffset();
        TitleStyle.fontStyle = FontStyle.Bold;
        TitleStyle.normal.textColor = TextColor;

        SliderStyle = new GUIStyle { fixedHeight = 8, margin = new RectOffset(), padding = new RectOffset(), border = new RectOffset() };
        SliderThumbStyle = new GUIStyle { fixedWidth = 12, fixedHeight = 12, margin = new RectOffset(0, 0, -2, -2), padding = new RectOffset(), border = new RectOffset() };
        ApplyBackground(SliderThumbStyle, SliderThumbtex);

        ScrollSkin = UnityEngine.Object.Instantiate(GUI.skin);
        ScrollSkin.scrollView = new GUIStyle();
        ScrollSkin.verticalScrollbar = new GUIStyle
        {
            name = "verticalScrollbar", fixedWidth = 8,
            margin = new RectOffset(4, 0, 2, 2), padding = new RectOffset(1, 1, 1, 1)
        };
        ApplyBackground(ScrollSkin.verticalScrollbar, ScrollTrack);
        ScrollSkin.verticalScrollbarThumb = new GUIStyle
        {
            name = "verticalScrollbarThumb", fixedWidth = 6,
            margin = new RectOffset(), padding = new RectOffset(), stretchHeight = true
        };
        ApplyBackground(ScrollSkin.verticalScrollbarThumb, LineTex);
        ScrollSkin.verticalScrollbarUpButton = new GUIStyle { name = "verticalScrollbarUpButton", fixedHeight = 0 };
        ScrollSkin.verticalScrollbarDownButton = new GUIStyle { name = "verticalScrollbarDownButton", fixedHeight = 0 };
    }

    public static void ApplyBackground(GUIStyle style, Texture2D tex)
    {
        foreach (GUIStyleState S in new[]
        {
            style.normal, style.hover, style.active, style.focused,
            style.onNormal, style.onHover, style.onActive, style.onFocused
        })
        {
            S.background = tex;
            S.textColor = TextColor;
        }
    }

    public static void Shutdown()
    {
        foreach (Texture2D? H in new[] { Logo, LineTex, Windowtex, Background, Hovertex, Pressedtex, SliderTrack, SliderThumbtex, ScrollTrack })
            if (H != null) UnityEngine.Object.Destroy(H);
        if (ScrollSkin != null) UnityEngine.Object.Destroy(ScrollSkin);
        ScrollSkin = null;
        Logo = LineTex = Windowtex = Background = Hovertex = Pressedtex = SliderTrack = SliderThumbtex = ScrollTrack = null;
        WindowStyle = Buttonss = SelectedButton = SliderStyle = SliderThumbStyle = SubtextStyle = TitleStyle = DropdownButton = DropdownOption = BoxStyle = EntryStyle = FooterStyle = null;
    }
}
