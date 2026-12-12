namespace Astras_PullMod.Libraries.Input;

public static class InputBase
{
    public static string[] InputNames =
    {
        "Right Grip",
        "Left Grip",
        "Right Trigger",
        "Left Trigger",
        "Right Joystick (H)",
        "Left Joystick (H)",
        "A Button",
        "B Button",
        "Y Buttton",
        "X Button",
        "Left Wand",
        "Right Wand"
    };

    public static Func<bool>[] Inputs =
    {
        () => InputLib.RightGrab,
        () => InputLib.LeftGrab,
        () => InputLib.RightTrigger,
        () => InputLib.LeftTrigger,
        () => InputLib.RightJoystickClick,
        () => InputLib.LeftJoystickClick,
        () => InputLib.RightControllerAButton,
        () => InputLib.RightControllerBButton,
        () => InputLib.LeftControllerYButton,
        () => InputLib.LeftControllerXButton,
        () => InputLib.LeftControllerXButton && InputLib.LeftControllerYButton,
        () => InputLib.RightControllerAButton && InputLib.RightControllerBButton
    };
    public static int SelectedIndex = 0;

    public static bool Pressed => SelectedIndex >= 0 && SelectedIndex < Inputs.Length && (Inputs[SelectedIndex]?.Invoke() ?? false);
}
