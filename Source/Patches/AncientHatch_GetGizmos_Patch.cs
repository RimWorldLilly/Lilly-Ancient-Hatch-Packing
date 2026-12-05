using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace Lilly.AncientHatchPacking.Patches
{
    /// <summary>
    /// 고대 저장고 입구에서 연결된 지역의 보관함을 일괄 개방하는 명령을 추가한다.
    /// </summary>
    [HarmonyPatch(typeof(AncientHatch), nameof(AncientHatch.GetGizmos))]
    internal static class AncientHatch_GetGizmos_Patch
    {
        private static readonly Texture2D OpenIcon =
            ContentFinder<Texture2D>.Get("UI/Designators/Open", true);

        private static void Postfix(AncientHatch __instance, ref IEnumerable<Gizmo> __result)
        {
            if (__instance == null || __instance.def?.defName != "AncientHatch")
            {
                return;
            }

            IEnumerable<Gizmo> originalGizmos = __result ?? Enumerable.Empty<Gizmo>();
            __result = AppendCommands(originalGizmos, __instance);
        }

        private static IEnumerable<Gizmo> AppendCommands(IEnumerable<Gizmo> original, AncientHatch entrance)
        {
            foreach (Gizmo gizmo in original)
            {
                yield return gizmo;
            }

            yield return new Command_Action
            {
                defaultLabel = "Lilly_AHP_OpenAll_ConnectedStorage".Translate(),
                defaultDesc = "Lilly_AHP_OpenAll_ConnectedStorage_Desc".Translate(),
                defaultIcon = OpenIcon,
                action = () => PortalPackingUtility.OpenEverything(entrance)
            };
        }
    }
}
