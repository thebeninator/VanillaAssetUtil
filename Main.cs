using System;
using System.Linq;
using GHPC.Mission;
using GHPC.Utility;
using MelonLoader;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Profiling;
using VanillaAssetUtil;
using VanillaAssetUtil.AssetUtil;
using VanillaAssetUtil.ModUtil;

[assembly: MelonPriority(-500)]
[assembly: MelonInfo(typeof(Mod), "Vanilla Asset Util", "1.0.3", "ATLAS")]
[assembly: MelonGame("Radian Simulations LLC", "GHPC")]

namespace VanillaAssetUtil
{
    public class Profiler2 : MonoBehaviour
    {
        void Update()
        {
            if (Input.GetKeyDown(KeyCode.K))
            {
                double exp = Math.Pow(1024, 3);
                MelonLogger.Msg("Total Reserved (by Unity): " + Profiler.GetTotalReservedMemoryLong() / exp + " GB");
                MelonLogger.Msg("Allocated (by Unity): " + Profiler.GetTotalAllocatedMemoryLong() / exp + " GB");
                MelonLogger.Msg("Reserved but not allocated (by Unity): " + Profiler.GetTotalUnusedReservedMemoryLong() / exp + " GB");
                MelonLogger.Msg("Heap size: " + Profiler.GetMonoHeapSizeLong() / exp + " GB");
                MelonLogger.Msg("Heap used: " + Profiler.GetMonoUsedSizeLong() / exp + " GB\n");
            }
        }
    }

    public class Mod : MelonMod
    {
        private int valid_scene_count = 0;
        private static AssetReference tc_ref;
        //internal static MelonPreferences_Entry<bool> legacy_mode;
        internal static MelonPreferences_Entry<bool> profiler;

        public override void OnInitializeMelon()
        {
            MelonPreferences_Category cfg = MelonPreferences.CreateCategory("VanillaAssetUtil");
            profiler = cfg.CreateEntry<bool>("Memory Profiler", false);
            profiler.Description = "Press K while in a mission to display memory usage stats in MelonLoader console";
        }

        public override void OnSceneWasLoaded(int build_idx, string scene_name)
        {
            if (Util.MenuScreensWithLoader.Contains(scene_name))
            {
                if (tc_ref == null)
                {
                    UnitPrefabLookupScriptable lookup_all_units = Resources.FindObjectsOfTypeAll<UnitPrefabLookupScriptable>().FirstOrDefault();
                    tc_ref = lookup_all_units?.GetPrefab("TC") ?? null;
                }

                if (tc_ref != null && tc_ref.Asset != null)
                {
                    tc_ref.ReleaseAsset();
                }

                return;
            }

            valid_scene_count++;

            if (valid_scene_count == 1)
            {
                AssetPrefabReferenceDatabase.Create(build_idx);
            }

            if (valid_scene_count == 2)
            {
                AssetPrefabReferenceDatabase ref_db = AssetPrefabReferenceDatabase.Instance;

                //StateController.RunOrDefer(GameState.GameReady, new GameStateEventHandler(ref_db.ReleaseTempVanillaAssetsDeferred), GameStatePriority.Lowest);

                valid_scene_count = 0;

                if (profiler.Value)
                {
                    GameObject s = new GameObject();
                    s.AddComponent<Profiler2>();
                }
            }
        }
    }
}
