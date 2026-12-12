using UnityEngine;
using BepInEx;
using Astras_PullMod.Core;
using Astras_PullMod.Stuff;
using Astras_PullMod.Libraries;

namespace Astras_PullMod;

[BepInPlugin(Constantss.GUID, Constantss.Name, Constantss.Version)]
public class Plugin : BaseUnityPlugin
{
    private GameObject? PluginOBJ;
    private void Awake()
    {
        PluginOBJ = new GameObject(Constantss.ObjectName);
        PluginOBJ.AddComponent<Main>();

        DontDestroyOnLoad(PluginOBJ);
    }

    private void OnDestroy()
    {
        if (PluginOBJ != null) Destroy(PluginOBJ);
    }
}
