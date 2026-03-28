using System;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;

namespace ScoutmasterVFXResetter;

[BepInAutoPlugin]
public partial class Plugin : BaseUnityPlugin
{
    private ConfigEntry<KeyCode> _configResetKey;
    internal static ManualLogSource Log { get; private set; } = null!;

    public int STRENGTHID = Shader.PropertyToID("_Strength");
    private Material scaryVFXMaterial;

    private void Awake()
    {
        // BepInEx gives us a logger which we can use to log information.
        // See https://lethal.wiki/dev/fundamentals/logging
        Log = Logger;
        
        _configResetKey = this.Config.Bind(
            section: "Push Settings",
            key: "SelfPushKey",
            defaultValue: KeyCode.F3,
            description: "The keyboard key used to reset the Scoutmaster VFX. Example: F, E, G, etc."
        );
        
        Log.LogInfo($"Plugin {Name} is loaded!");
    }
    
    public KeyCode ResetKey => _configResetKey.Value;

    private void Update()
    {
        if (Input.GetKeyDown(ResetKey))
        {
            if (Scoutmaster.GetPrimaryScoutmaster(out var sc))
            {
                Log.LogInfo($"Found {sc.name}");
                scaryVFXMaterial ??= sc.mat;
            }
            else
            {
                Log.LogInfo($"No scoutmasters were found.");
                if (!scaryVFXMaterial)
                {
                    Log.LogInfo($"M_VFX_Scary Material was not found. Fetching M_VFX_Scary manually.");
                    var data = Resources.FindObjectsOfTypeAll<UniversalRendererData>();

                    Log.LogInfo($"Found {data.Length} URDs.");
                    
                    
                    
                    foreach (var universalRendererData in data)
                    {
                        if (universalRendererData.name != "URP_Renderer")
                        {
                            continue;
                        }

                        foreach (var rf in universalRendererData.rendererFeatures)
                        {
                            if (rf is not FullScreenPassRendererFeature ffsr)
                            {
                                continue;
                            }

                            if (ffsr.passMaterial.name == "M_VFX_Scary")
                            {
                                scaryVFXMaterial = ffsr.passMaterial;
                            }
                        }
                    }
                }
            }

            if (scaryVFXMaterial)
            {
                Log.LogInfo($"Setting value {STRENGTHID} of {scaryVFXMaterial.name} to 0.");
                scaryVFXMaterial?.SetFloat(STRENGTHID, 0f);
            }
        }
    }
}