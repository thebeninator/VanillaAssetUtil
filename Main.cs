using System.Linq;
using GHPC.Mission;
using GHPC.State;
using MelonLoader;
using UnityEngine;
using UnityEngine.AddressableAssets;
using VanillaAssetUtil;
using VanillaAssetUtil.AssetUtil;
using VanillaAssetUtil.ModUtil;

[assembly: MelonPriority(-500)]
[assembly: MelonInfo(typeof(Mod), "Vanilla Asset Util", "1.0.2B", "ATLAS")]
[assembly: MelonGame("Radian Simulations LLC", "GHPC")]

namespace VanillaAssetUtil
{
    public class Mod : MelonMod
    {
        private int valid_scene_count = 0;
        private static AssetReference tc_ref;
        internal static MelonPreferences_Entry<bool> legacy_mode;

        public override void OnInitializeMelon()
        {
            MelonPreferences_Category cfg = MelonPreferences.CreateCategory("VanillaAssetUtil");
            legacy_mode = cfg.CreateEntry<bool>("Legacy Mode", false);
            legacy_mode.Description = "Prevents temporary vanilla assets from being unloaded during a mission. " +
                "Increases memory usage but helps ensure compatibility with other mods";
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

                StateController.RunOrDefer(GameState.GameReady, new GameStateEventHandler(ref_db.ReleaseTempVanillaAssetsDeferred), GameStatePriority.Lowest);

                valid_scene_count = 0;
            }
        }
    }
}
