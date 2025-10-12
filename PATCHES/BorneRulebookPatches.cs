using DiskCardGame;
using HarmonyLib;
using InscryptionAPI.Card;
using SmallTweak_Hydra.Configuration;
using System.Linq;

namespace SmallTweak_Borne.PATCHES
{
    // Patch adapted from GrimoraMod style: replace HydraEgg rulebook description.
    [HarmonyPatch(typeof(RuleBookInfo))]
    internal static class BorneRulebookPatches
    {
        [HarmonyAfter(InscryptionAPI.InscryptionAPIPlugin.ModGUID)]
        [HarmonyPostfix, HarmonyPatch(nameof(RuleBookInfo.ConstructPageData), typeof(AbilityMetaCategory))]
        public static void PostfixUpdateHydraEggRulebook(AbilityMetaCategory metaCategory)
        {
            if (InitConfig.AirborneAttackAirborne.Value)
            {
                var airborneInfo = AbilityManager.AllAbilityInfos.FirstOrDefault(i => i.ability == Ability.Flying);
                if (airborneInfo == null)
                    return;
                airborneInfo.rulebookDescription =
                    "[creature] will strike an opponent directly, even if there is a creature opposing it, unless the creature has this sigil.";
            }
            if (InitConfig.WaterborneAttackWaterborne.Value)
            {
                var submergeInfo = AbilityManager.AllAbilityInfos.FirstOrDefault(i => i.ability == Ability.Submerge);
                if (submergeInfo == null)
                    return;
                submergeInfo.rulebookDescription =
                    "[creature] submerges itself during its opponent's turn. While submerged, opposing creatures attack its owner directly, unless that creature has this sigil.";
                var submergeSquidInfo = AbilityManager.AllAbilityInfos.FirstOrDefault(i => i.ability == Ability.SubmergeSquid);
                if (submergeSquidInfo == null)
                    return;
                submergeSquidInfo.rulebookDescription =
                    "[creature] submerges itself during its opponent's turn. While submerged, opposing creatures attack its owner directly, unless that creature has this sigil.";
            }
        }
    }
}