using HarmonyLib;
using ICities;
using System.Reflection;
using UnityEngine;

namespace DistrictDispatch
{
    public class Patcher : LoadingExtensionBase
    {
        private Harmony _harmony;

        public override void OnLevelLoaded(LoadMode mode)
        {
            if (mode == LoadMode.NewGame || mode == LoadMode.LoadGame)
            {
                _harmony = new Harmony("com.districtdispatch.patch");
                _harmony.PatchAll(Assembly.GetExecutingAssembly());

                Debug.Log("[District Dispatch] Harmony patches applied.");
            }
        }

        public override void OnLevelUnloading()
        {
            if (_harmony != null)
            {
                _harmony.UnpatchAll("com.districtdispatch.patch");
                Debug.Log("[District Dispatch] Harmony patches removed.");
            }
        }
    }
}