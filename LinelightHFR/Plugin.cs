using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace LinelightHFR;

[BepInPlugin("dog.glacier.LinelightHFR", "LinelightHFR", "1.0.0")]
public class Plugin : BaseUnityPlugin
{
    internal static new ManualLogSource Logger;
        
    private void Awake()
    {
        // Plugin startup logic
        Logger = base.Logger;
        Logger.LogInfo($"I'm up!");

        Harmony harmony = new Harmony("dog.glacier.LinelightHFR");
        harmony.PatchAll();
        Logger.LogInfo($"High framerate patches applied!");
    }

    [HarmonyPatch(typeof(Cart), nameof(Cart.FixedUpdate))]
    class OnCartUpdatePatch
    {
        public static bool Prefix(Cart __instance)
        {
            if (__instance.GetComponent<UpdateDriver>() == null)
            {
                var driver = __instance.gameObject.AddComponent<UpdateDriver>();
                driver.target = __instance;
                Logger.LogInfo($"A cart's framerate was raised");
            }
            return true;
        }
    }

    public class UpdateDriver : MonoBehaviour
    {
        public Cart target;
        void Update()
        {
            if (target == null) return;
            target.cartBody.UpdateVisuals();
        }
    }
}
