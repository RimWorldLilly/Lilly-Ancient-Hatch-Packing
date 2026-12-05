using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace Lilly.AncientHatchPacking.Patches
{
    /// <summary>
    /// Odyssey의 고대 저장고 출구(AncientHatchExit)에 일괄 포장 명령을 추가한다.
    /// AncientHatchExit는 원본 코드에서 PocketMapExit로 생성된다.
    /// </summary>
    [HarmonyPatch(typeof(PocketMapExit), nameof(PocketMapExit.GetGizmos))]
    internal static class PocketMapExit_GetGizmos_Patch
    {
        private const string AncientHatchExitDefName = "AncientHatchExit";

        private static void Postfix(PocketMapExit __instance, ref IEnumerable<Gizmo> __result)
        {
            if (__instance == null || __instance.def?.defName != AncientHatchExitDefName)
            {
                return;
            }

            IEnumerable<Gizmo> originalGizmos = __result ?? Enumerable.Empty<Gizmo>();
            __result = AppendPackingGizmo(originalGizmos, __instance);
        }

        private static IEnumerable<Gizmo> AppendPackingGizmo(IEnumerable<Gizmo> original, PocketMapExit exit)
        {
            foreach (Gizmo gizmo in original)
            {
                yield return gizmo;
            }

            yield return new Command_Action
            {
                defaultLabel = "Lilly_AHP_PackAll".Translate(),
                defaultDesc = "Lilly_AHP_PackAll_Desc".Translate(),
                defaultIcon = exit.def.uiIcon,
                action = () => PortalPackingUtility.PackEverything(exit)
            };
        }
    }
}
