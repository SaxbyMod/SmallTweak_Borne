using DiskCardGame;
using HarmonyLib;
using SmallTweak_Hydra.Configuration;
using System.Collections.Generic;

namespace SmallTweak_Borne.PATCHES
{
    [HarmonyPatch]
    internal static class PlayablePatches
    {
        [HarmonyPrefix, HarmonyPatch(typeof(PlayableCard), nameof(PlayableCard.CanAttackDirectly))]
        public static bool PrefixCanAttackDirectly(CardSlot opposingSlot, ref bool __result, PlayableCard __instance)
        {
            bool result;
            if (InitConfig.WaterborneAttackWaterborne.Value && InitConfig.AirborneAttackAirborne.Value)
            {
                result = opposingSlot.Card == null || (__instance.HasAbility(Ability.Flying) && !opposingSlot.Card.HasAbility(Ability.Reach)) && !opposingSlot.Card.HasAbility(Ability.Flying) || (opposingSlot.Card.FaceDown && !__instance.HasAbility(Ability.Submerge));
                if (opposingSlot.Card != null && opposingSlot.Card.FaceDown && __instance.HasAbility(Ability.Submerge))
                {
                    opposingSlot.Card.SetFaceDown(false);
                }
            } else if (InitConfig.WaterborneAttackWaterborne.Value)
            {
                result = opposingSlot.Card == null || (__instance.HasAbility(Ability.Flying) && !opposingSlot.Card.HasAbility(Ability.Reach)) || (opposingSlot.Card.FaceDown && !__instance.HasAbility(Ability.Submerge));
                if (opposingSlot.Card != null && opposingSlot.Card.FaceDown && __instance.HasAbility(Ability.Submerge))
                {
                    opposingSlot.Card.SetFaceDown(false);
                }
            } else if (InitConfig.AirborneAttackAirborne.Value)
            {
                result = opposingSlot.Card == null || (__instance.HasAbility(Ability.Flying) && !opposingSlot.Card.HasAbility(Ability.Reach)) && !opposingSlot.Card.HasAbility(Ability.Flying) || (opposingSlot.Card.FaceDown);
            }
            else
            {
                result = opposingSlot.Card == null || (__instance.HasAbility(Ability.Flying) && !opposingSlot.Card.HasAbility(Ability.Reach)) || (opposingSlot.Card.FaceDown);
            }
            __result = result;
            return false;
        }
    }
}