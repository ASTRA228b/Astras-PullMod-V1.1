using UnityEngine;
using GorillaLocomotion;
using Astras_PullMod.Libraries.Input;
using Astras_PullMod.Core.Preset;
using static Astras_PullMod.Stuff.Enums;
using static Astras_PullMod.Stuff.Variables;

namespace Astras_PullMod.Core.MainSystems;

public static class PullSystem
{
    public struct PreviewState
    {
        public bool Initialized, LastLeftTouch, LastRightTouch, LastPressed, ToggleActive;
        public float ReleaseTime, TouchTime;
        public PullMethods.MethodState Method;
    }

    public static PreviewState State;
    private static readonly PresetData Settings = new();
    private static GTPlayer? LastPlayer;

    public static bool Preview(PresetData H, bool LeftTouch, bool RightTouch, bool Pressed, float DeltaTime, ref PreviewState S)
    {
        DeltaTime = PresetHelpers.Range(DeltaTime, 0f, 1f, 0f);
        if (!H.PullEnabled)
        {
            S = default;
            return false;
        }
        if (!S.Initialized)
        {
            S.LastLeftTouch = LeftTouch;
            S.LastRightTouch = RightTouch;
            S.LastPressed = Pressed;
            S.Initialized = true;
        }

        HandMode Hand = H.OGSlider ? HandMode.Both : H.Hand;
        bool Touch = CheckHand(Hand, LeftTouch, RightTouch);
        bool Release = CheckHand(Hand, !LeftTouch && S.LastLeftTouch, !RightTouch && S.LastRightTouch);
        bool Rising = Pressed && !S.LastPressed;
        S.ReleaseTime = Mathf.Max(0f, S.ReleaseTime - DeltaTime);
        S.TouchTime = Mathf.Max(0f, S.TouchTime - DeltaTime);
        if (Release) S.ReleaseTime = H.ReleaseWindow;
        if (Touch) S.TouchTime = H.TouchLinger;

        bool Active;
        if (H.OGSlider || H.Method == PullMode.Classic)
            Active = Pressed && Release;
        else
        {
            if (H.Activation == ActivationMode.Toggle && Rising) S.ToggleActive = !S.ToggleActive;
            Active = H.Activation switch
            {
                ActivationMode.Release => Pressed && S.ReleaseTime > 0f,
                ActivationMode.Touch => Pressed && (Touch || S.TouchTime > 0f),
                ActivationMode.Hold => Pressed,
                ActivationMode.Toggle => S.ToggleActive,
                _ => false
            };
        }
        S.LastLeftTouch = LeftTouch;
        S.LastRightTouch = RightTouch;
        S.LastPressed = Pressed;
        if (!Active) S.Method = default;
        return Active;
    }

    private static bool CheckHand(HandMode Hand, bool Left, bool Right)
    {
        return Hand switch { HandMode.Left => Left, HandMode.Right => Right, HandMode.Both => Left || Right, _ => false };
    }

    public static void FixedUpdate()
    {
        GTPlayer Player = GTPlayer.Instance;
        if (!PullEnabled || OGSlider || Player == null || GorillaTagger.Instance == null || GorillaTagger.Instance.rigidbody == null || ControllerInputPoller.instance == null)
        {
            Reset();
            return;
        }
        if (LastPlayer != Player || Settings.Method != CurrentMode || Settings.Hand != CurrentHand || Settings.Activation != CurrentActivation || Settings.InputIndex != InputBase.SelectedIndex)
            State = default;
        LastPlayer = Player;
        PresetHelpers.Capture(Settings);
        bool Pressed = InputBase.Pressed;
        if (!Preview(Settings, Player.IsHandTouching(true), Player.IsHandTouching(false), Pressed, Time.fixedDeltaTime, ref State)) return;

        Vector3 Forward = Player.bodyCollider != null ? Player.bodyCollider.transform.forward : Player.transform.forward;
        Player.transform.position += PullMethods.Run(Settings, GorillaTagger.Instance.rigidbody.linearVelocity, Forward, Time.fixedDeltaTime, ref State.Method);
    }

    public static void Reset()
    {
        State = default;
        LastPlayer = null;
    }
}
