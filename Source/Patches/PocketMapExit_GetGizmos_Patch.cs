using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace Lilly.AncientHatchPacking.Patches
{
    /// <summary>
    /// Odyssey의 고대 저장고 출구(AncientHatchExit)에 일괄 포장/해킹/열기 명령을 추가한다.
    /// AncientHatchExit는 원본 코드에서 PocketMapExit로 생성된다.
    /// </summary>
    [HarmonyPatch(typeof(PocketMapExit), nameof(PocketMapExit.GetGizmos))]
    internal static class PocketMapExit_GetGizmos_Patch
    {
        private const string AncientHatchExitDefName = "AncientHatchExit";

        private static readonly Texture2D HackIcon =
            ContentFinder<Texture2D>.Get("UI/Commands/Hack", true);

        private static readonly Texture2D OpenIcon =
            ContentFinder<Texture2D>.Get("UI/Designators/Open", true);

        private static void Postfix(PocketMapExit __instance, ref IEnumerable<Gizmo> __result)
        {
            if (__instance == null || __instance.def?.defName != AncientHatchExitDefName)
            {
                return;
            }

            IEnumerable<Gizmo> originalGizmos = __result ?? Enumerable.Empty<Gizmo>();
            __result = AppendCommands(originalGizmos, __instance);
        }

        private static IEnumerable<Gizmo> AppendCommands(IEnumerable<Gizmo> original, PocketMapExit exit)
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

            yield return new Command_Action
            {
                defaultLabel = "Lilly_AHP_HackAll".Translate(),
                defaultDesc = "Lilly_AHP_HackAll_Desc".Translate(),
                defaultIcon = HackIcon,
                action = () => PortalPackingUtility.HackEverything(exit)
            };

            yield return new Command_Action
            {
                defaultLabel = "Lilly_AHP_OpenAll".Translate(),
                defaultDesc = "Lilly_AHP_OpenAll_Desc".Translate(),
                defaultIcon = OpenIcon,
                action = () => PortalPackingUtility.OpenEverything(exit)
            };
        }
    }
}
