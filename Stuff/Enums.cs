namespace Astras_PullMod.Stuff;

public static class Enums
{
    public enum PullMode
    {
        Classic = 0,
        Smooth = 1,
        Dynamic = 2,
        Default = 3,
        Stable = 4,
        Elastic = 5,
        Directional = 6,
        Curve = 7
    }

    public enum HandMode
    {
        Both,
        Left,
        Right
    }

    public enum ActivationMode
    {
        Release,
        Touch,
        Hold,
        Toggle
    }

    public enum Category
    {
        Pull,
        Speed,
        Presets,
        Settings
    }
}
