using System.Reflection;
using UnityEngine;

namespace Astras_PullMod.Core.GUIHelpers;

public static class Texturing
{
    public static Texture2D MakeTextures(int ww, int hh, Color C)
    {
        Texture2D H = new(ww, hh);
        for (int x = 0; x < ww; x++)
            for (int y = 0; y < hh; y++)
                H.SetPixel(x, y, C);

        H.Apply();
        return H;
    }

    public static Texture2D ControlTexture(Color F, Color EG, bool OUT)
    {
        var texture = new Texture2D(32, 32, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear
        };
        float R = OUT ? 0 : 8;
        for (int Y = 0; Y < 32; Y++)
        {
            for (int X = 0; X < 32; X++)
            {
                float DX = Mathf.Abs(X - 15.5F) - (16 - R), DY = Mathf.Abs(Y - 15.5f) - (16 - R);
                float DIST = new Vector2(Mathf.Max(DX, 0), Mathf.Max(DY, 0)).magnitude + Mathf.Min(Mathf.Max(DX, DY), 0) - R;
                Color CCC = OUT && DIST > -2 ? EG : F;
                CCC.a *= Mathf.Clamp01(.5f - DIST);

                texture.SetPixel(X, Y, CCC);
            }
        }
        texture.Apply(false, false);
        return texture;
    }

    public static Texture2D? LoadImage(string AssemblySource)
    {
        using Stream? PNG = Assembly.GetExecutingAssembly().GetManifestResourceStream(AssemblySource);
        if (PNG == null) return null;
        byte[] datbyte = new byte[PNG.Length];
        using MemoryStream PNGStream = new();
        PNG.CopyTo(PNGStream);
        datbyte = PNGStream.ToArray();
        Texture2D H = new(2, 2, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };
        if (!H.LoadImage(datbyte))
        {
            GameObject.Destroy(H);
            return null;
        }
        return H;
    }
}
