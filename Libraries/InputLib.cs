using Valve.VR;

namespace Astras_PullMod.Libraries;

internal class InputLib
{
    public static bool RightGrab => ControllerInputPoller.instance.rightControllerGripFloat > 0.5f;
    public static bool LeftGrab => ControllerInputPoller.instance.leftControllerGripFloat > 0.5f;
    public static bool RightTrigger => ControllerInputPoller.instance.rightControllerTriggerButton;
    public static bool LeftTrigger => ControllerInputPoller.instance.leftControllerTriggerButton;
        
    public static bool RightControllerAButton => ControllerInputPoller.instance.rightControllerPrimaryButton;
         
    public static bool RightControllerBButton => ControllerInputPoller.instance.rightControllerSecondaryButton;
         
    public static bool LeftControllerYButton => ControllerInputPoller.instance.leftControllerPrimaryButton;
        
    public static bool LeftControllerXButton => ControllerInputPoller.instance.leftControllerSecondaryButton;
                                                                                                              
                     
    public static bool RightJoystickClick
    {
        get
        {
            if (SteamVR_Actions.gorillaTag_RightJoystickClick == null)
                return false;

            return SteamVR_Actions.gorillaTag_RightJoystickClick.state;
        }
    }

    public static bool LeftJoystickClick
    {
        get
        {
            if (SteamVR_Actions.gorillaTag_LeftJoystickClick == null)
                return false;

            return SteamVR_Actions.gorillaTag_LeftJoystickClick.state;
        }
    }
}