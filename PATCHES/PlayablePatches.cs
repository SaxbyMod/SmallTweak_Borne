using DiskCardGame;
using HarmonyLib;
using System.Collections.Generic;

namespace SmallTweak_Borne.PATCHES
{
    [HarmonyPatch]
    internal static class PlayablePatches
    {
        [HarmonyPrefix, HarmonyPatch(typeof(PlayableCard), nameof(PlayableCard.CanAttackDirectly))]
        public static bool PrefixCanAttackDirectly(CardSlot opposingSlot, ref bool __result, PlayableCard __instance)
        {
            bool result = opposingSlot.Card == null || (__instance.HasAbility(Ability.Flying) && !opposingSlot.Card.HasAbility(Ability.Reach)) && !opposingSlot.Card.HasAbility(Ability.Flying) || (opposingSlot.Card.FaceDown && !__instance.HasAbility(Ability.Submerge));
            if (opposingSlot.Card != null && opposingSlot.Card.FaceDown && __instance.HasAbility(Ability.Submerge))
            {
                opposingSlot.Card.SetFaceDown(false);
            }
            __result = result;
            return false;
        }
    }
}