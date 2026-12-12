using UnityEngine;
using UnityEngine.InputSystem;
using Astras_PullMod.Core.Managers;
using Astras_PullMod.Core.Preset;
using Astras_PullMod.Core.MainSystems;
using Astras_PullMod.Core.GUIHelpers;
using Astras_PullMod.Libraries.Input;
using Astras_PullMod.Stuff;
using static Astras_PullMod.Stuff.Variables;
using static Astras_PullMod.Stuff.Enums;

namespace Astras_PullMod.Core;

public class Main : MonoBehaviour
{
    private Rect Window = new(155, 155, 400, 430);
    private bool Open, AdvancedSettings;
    private bool LayoutOGMode, LayoutAdvancedSettings;
    private bool LayoutShowPerformance;
    private PullMode LayoutMethod;
    private Category LayoutCategory;
    private Vector2 Scroll;
    private string PresetName = "", PendingAction = "", ActionMessage = "";
    private int SelectedPreset, WindowRevision = -1;
    private readonly string[] Tabs = { "Main", "Speed", "Presets", "Settings" };
    private static readonly string[] Hands = Enum.GetNames(typeof(HandMode));
    private static readonly string[] Activations = Enum.GetNames(typeof(ActivationMode));

    private void Start()
    {
        ModManager.INIT();
        SyncWindow();
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.pKey.wasPressedThisFrame)
        {
            Open = !Open;
            MenuHelper.CloseDropdowns();
        }
        ModManager.Update(Open);
    }

    private void FixedUpdate() => ModManager.FixedUpdate();
    private void LateUpdate() => ModManager.LateUpdate();
    private void OnDestroy() => ModManager.Shutdown();

    private void SyncWindow()
    {
        Window.x = ConfigManager.Config.WindowX;
        Window.y = ConfigManager.Config.WindowY;
        WindowRevision = ModManager.Revision;
        Scroll = Vector2.zero;
    }

    private void OnGUI()
    {
        if (!Open || !ModManager.Loaded) return;
        if (Event.current.type == EventType.Layout)
        {
            RunAction();
            if (WindowRevision != ModManager.Revision) SyncWindow();
            LayoutCategory = CurrentCategory;
            LayoutOGMode = OGSlider;
            LayoutAdvancedSettings = AdvancedSettings;
            LayoutMethod = CurrentMode;
            LayoutShowPerformance = ConfigManager.Config.ShowFPS;
        }
        ModManager.InitGUI();
        Matrix4x4 PreviousMatrix = GUI.matrix;
        GUISkin PreviousSkin = GUI.skin;
        Color PreviousColor = GUI.color, PreviousContentColor = GUI.contentColor, PreviousBackgroundColor = GUI.backgroundColor;
        bool PreviouslyEnabled = GUI.enabled;
        ModManager.BeginGUI();
        try
        {
            GUI.matrix = Matrix4x4.identity;
            GUI.color = GUI.contentColor = GUI.backgroundColor = UnityEngine.Color.white;
            GUI.enabled = true;
            GUI.skin = GlobalStyles.ScrollSkin;
            Window.width = 400f;
            Window.height = 430f;
            Window.x = Mathf.Clamp(Window.x, 0f, Mathf.Max(0f, Screen.width - Window.width));
            Window.y = Mathf.Clamp(Window.y, 0f, Mathf.Max(0f, Screen.height - Window.height));
            Window = GUILayout.Window(987065, Window, UIM, "", GlobalStyles.WindowStyle, GUILayout.Width(400), GUILayout.Height(430));
            ConfigManager.SetWindow(Window);
        }
        finally
        {
            ModManager.EndGUI();
            GUI.matrix = PreviousMatrix;
            GUI.skin = PreviousSkin;
            GUI.color = PreviousColor;
            GUI.contentColor = PreviousContentColor;
            GUI.backgroundColor = PreviousBackgroundColor;
            GUI.enabled = PreviouslyEnabled;
        }
    }

    private void UIM(int id)
    {
        MenuHelper.Header(Constantss.Name);
        GUILayout.BeginHorizontal();
        for (int CategoryIndex = 0; CategoryIndex < Tabs.Length; CategoryIndex++)
        {
            if (CategoryIndex > 0) GUILayout.Space(4f);
            if (MenuHelper.SButton(Tabs[CategoryIndex], (int)LayoutCategory == CategoryIndex, GUILayout.Width(ColumnWidth(Tabs.Length))))
            {
                CurrentCategory = (Category)CategoryIndex;
                ActionMessage = "";
                Scroll = Vector2.zero;
                MenuHelper.CloseDropdowns();
                GUI.FocusControl(null);
            }
        }
        GUILayout.EndHorizontal();
        GUILayout.Space(4f);
        Scroll = GUILayout.BeginScrollView(Scroll, false, false, GUILayout.ExpandHeight(true));
        switch (LayoutCategory)
        {
            case Category.Pull: Pull(); break;
            case Category.Speed: Speed(); break;
            case Category.Presets: Presets(); break;
            case Category.Settings: Settings(); break;
        }
        GUILayout.EndScrollView();
        MenuHelper.Line();
        GUILayout.BeginHorizontal();
        string Footer = ActionMessage.Length > 0 ? ActionMessage : LayoutShowPerformance ? Performance.GetInfo() : "v" + Constantss.Version;
        GUILayout.Label(Footer, GlobalStyles.FooterStyle, GUILayout.Height(28));
        GUILayout.FlexibleSpace();
        if (MenuHelper.Button("Close", GUILayout.Width(64))) Open = false;
        GUILayout.EndHorizontal();
        GUI.DragWindow();
    }

    private float ColumnWidth(int Count)
    {
        return (Window.width - 20f - (Count - 1) * 4f) / Count;
    }

    private void Pull()
    {
        GUILayout.BeginHorizontal();
        PullEnabled = MenuHelper.Toggle("Pull Mod", PullEnabled, GUILayout.MinWidth(0), GUILayout.MaxWidth(ColumnWidth(2)), GUILayout.ExpandWidth(true));
        GUILayout.Space(4f);
        bool OGMode = MenuHelper.Toggle("OG Mode", OGSlider, GUILayout.MinWidth(0), GUILayout.MaxWidth(ColumnWidth(2)), GUILayout.ExpandWidth(true));
        GUILayout.EndHorizontal();
        if (OGMode != OGSlider) { OGSlider = OGMode; PullSystem.Reset(); MenuHelper.CloseDropdowns(); }
        if (LayoutOGMode)
        {
            LegacyPower = MenuHelper.LSlider("Pull strength", LegacyPower, .001f, 5f);
            MenuHelper.Subtext("Basic pull | single release");
            return;
        }
        PullPower = MenuHelper.LSlider("Pull power", PullPower, .001f, .2f);
        UpHillPull = MenuHelper.LSlider("Uphill power", UpHillPull, .001f, .1f);
        int MethodIndex = Array.IndexOf(PullMethods.Modes, CurrentMode);
        CurrentMode = PullMethods.Modes[MenuHelper.LDropdown("Method", "Method", PullMethods.Names, MethodIndex)];
        if (MenuHelper.Button(AdvancedSettings ? "Advanced [-]" : "Advanced [+]"))
        {
            AdvancedSettings = !AdvancedSettings;
            MenuHelper.CloseDropdowns();
        }
        if (!LayoutAdvancedSettings) return;
        InputBase.SelectedIndex = MenuHelper.LDropdown("Input", "Input", InputBase.InputNames, InputBase.SelectedIndex);
        CurrentHand = (HandMode)MenuHelper.LDropdown("Hand", "Hand", Hands, (int)CurrentHand);
        GUI.enabled = LayoutMethod != PullMode.Classic;
        int ActivationIndex = LayoutMethod == PullMode.Classic ? (int)ActivationMode.Release : (int)CurrentActivation;
        int SelectedActivation = MenuHelper.LDropdown("Activation", "Activation", Activations, ActivationIndex);
        if (LayoutMethod != PullMode.Classic) CurrentActivation = (ActivationMode)SelectedActivation;
        GUI.enabled = true;
        if (LayoutMethod != PullMode.Classic)
        {
            MaxPull = MenuHelper.LSlider("Max pull", MaxPull, .01f, 1f);
            ClampVelocity = MenuHelper.Toggle("Velocity clamp", ClampVelocity);
            MaxVelocity = MenuHelper.LSlider("Max velocity", MaxVelocity, 1f, 150f, "F1");
            ReleaseWindow = MenuHelper.LSlider("Release window", ReleaseWindow, .01f, .5f);
            TouchLinger = MenuHelper.LSlider("Touch linger", TouchLinger, 0f, .5f);
        }
        if (LayoutMethod == PullMode.Dynamic) Momentum = MenuHelper.LSlider("Momentum", Momentum, 0f, .05f, "F4");
        if (LayoutMethod == PullMode.Smooth) Smoothing = MenuHelper.LSlider("Smoothing", Smoothing, 1f, 30f, "F1");
        if (LayoutMethod == PullMode.Elastic || LayoutMethod == PullMode.Directional || LayoutMethod == PullMode.Curve)
            ExtraPower = MenuHelper.LSlider("Extra power", ExtraPower, .1f, 10f, "F2");
    }

    private void Speed()
    {
        SpeedEnabled = MenuHelper.Toggle("Speed Boost", SpeedEnabled);
        SpeedOnlyWithPull = MenuHelper.Toggle("Only with pull", SpeedOnlyWithPull);
        SpeedValue = MenuHelper.LSlider("Max jump speed", SpeedValue, 0f, 30f, "F1");
        Multiplier = MenuHelper.LSlider("Jump multiplier", Multiplier, .1f, 5f, "F2");
        GUILayout.BeginHorizontal();
        if (MenuHelper.Button("Normal", GUILayout.MinWidth(0), GUILayout.MaxWidth(ColumnWidth(3)), GUILayout.ExpandWidth(true))) SpeedSystem.Normal();
        GUILayout.Space(4f);
        if (MenuHelper.Button("Boost", GUILayout.MinWidth(0), GUILayout.MaxWidth(ColumnWidth(3)), GUILayout.ExpandWidth(true))) SpeedSystem.Boost();
        GUILayout.Space(4f);
        if (MenuHelper.Button("Strong", GUILayout.MinWidth(0), GUILayout.MaxWidth(ColumnWidth(3)), GUILayout.ExpandWidth(true))) SpeedSystem.Strong();
        GUILayout.EndHorizontal();
    }

    private void Presets()
    {
        SelectedPreset = MenuHelper.LDropdown("Preset", "Presets", PresetHelpers.GetNames(), SelectedPreset);
        if (MenuHelper.Button("Apply")) PendingAction = "Apply preset";
        GUILayout.Space(6);
        MenuHelper.Subtext("Name");
        PresetName = GUILayout.TextField(PresetName, 48, GlobalStyles.EntryStyle);
        GUILayout.BeginHorizontal();
        if (MenuHelper.Button("Save", GUILayout.MinWidth(0), GUILayout.MaxWidth(ColumnWidth(2)), GUILayout.ExpandWidth(true))) PendingAction = "Save preset";
        GUILayout.Space(4f);
        GUI.enabled = SelectedPreset >= 0 && SelectedPreset < PresetHelpers.Names.Length && !DefaultPresets.Contains(PresetHelpers.Names[SelectedPreset]);
        if (MenuHelper.Button("Delete", GUILayout.MinWidth(0), GUILayout.MaxWidth(ColumnWidth(2)), GUILayout.ExpandWidth(true))) PendingAction = "Delete preset";
        GUI.enabled = true;
        GUILayout.EndHorizontal();
    }

    private void Settings()
    {
        ConfigManager.Config.ShowFPS = MenuHelper.Toggle("Show FPS", ConfigManager.Config.ShowFPS);
        GUILayout.BeginHorizontal();
        if (MenuHelper.Button("Save config", GUILayout.MinWidth(0), GUILayout.MaxWidth(ColumnWidth(2)), GUILayout.ExpandWidth(true))) PendingAction = "Save";
        GUILayout.Space(4f);
        if (MenuHelper.Button("Load config", GUILayout.MinWidth(0), GUILayout.MaxWidth(ColumnWidth(2)), GUILayout.ExpandWidth(true))) PendingAction = "Load";
        GUILayout.EndHorizontal();
        GUILayout.BeginHorizontal();
        if (MenuHelper.Button("Reset movement", GUILayout.MinWidth(0), GUILayout.MaxWidth(ColumnWidth(2)), GUILayout.ExpandWidth(true))) PendingAction = "Reset";
        GUILayout.Space(4f);
        if (MenuHelper.Button("Reset GUI", GUILayout.MinWidth(0), GUILayout.MaxWidth(ColumnWidth(2)), GUILayout.ExpandWidth(true))) PendingAction = "Reset GUI";
        GUILayout.EndHorizontal();
    }

    private void RunAction()
    {
        string Action = PendingAction;
        PendingAction = "";
        switch (Action)
        {
            case "Save": ModManager.Save(); break;
            case "Load": ModManager.Load(); break;
            case "Reset": ModManager.Reset(); break;
            case "Reset GUI": ModManager.ResetGUI(); break;
            case "Apply preset": ModManager.ApplyPreset(SelectedPreset); break;
            case "Save preset": ModManager.SavePreset(PresetName); break;
            case "Delete preset":
                if (SelectedPreset >= 0 && SelectedPreset < PresetHelpers.Names.Length) ModManager.DeletePreset(PresetHelpers.Names[SelectedPreset]);
                break;
        }
        if (Action.Length > 0) ActionMessage = ModManager.Status;
        if (PresetHelpers.Names.Length > 0) SelectedPreset = Mathf.Clamp(SelectedPreset, 0, PresetHelpers.Names.Length - 1);
    }
}


