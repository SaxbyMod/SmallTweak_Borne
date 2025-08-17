using DiskCardGame;
using HarmonyLib;
using System.Collections.Generic;

namespace SmallTweak_Hydra.PATCHES
{
    [HarmonyPatch]
    internal static class PlayablePatches
    {
        [HarmonyPrefix, HarmonyPatch(typeof(PlayableCard), nameof(PlayableCard.CanAttackDirectly))]
        public static bool PrefixCanAttackDirectly(CardSlot opposingSlot, ref bool __result, PlayableCard __instance)
        {
            __result = opposingSlot.Card == null || (__instance.HasAbility(Ability.Flying) && !opposingSlot.Card.HasAbility(Ability.Reach)) && !opposingSlot.Card.HasAbility(Ability.Flying) || (opposingSlot.Card.FaceDown && !__instance.HasAbility(Ability.Submerge));;
            return false;
        }
    }
}