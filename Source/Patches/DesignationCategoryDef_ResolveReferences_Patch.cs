using System;
using HarmonyLib;
using Verse;

namespace Lilly.AncientHatchPacking.Patches
{
    /// <summary>
    /// 바닐라 Architect > Orders 카테고리에 일괄 포장 명령을 등록한다.
    /// ResolveReferences가 예약한 ResolveDesignators보다 먼저 클래스를 추가한다.
    /// </summary>
    [HarmonyPatch(typeof(DesignationCategoryDef), nameof(DesignationCategoryDef.ResolveReferences))]
    internal static class DesignationCategoryDef_ResolveReferences_Patch
    {
        private static void Prefix(DesignationCategoryDef __instance)
        {
            if (__instance == null || __instance.defName != "Orders")
            {
                return;
            }

            if (__instance.specialDesignatorClasses == null)
            {
                __instance.specialDesignatorClasses = new System.Collections.Generic.List<Type>();
            }

            Type designatorType = typeof(Designator_PackUnownedHostile);
            if (!__instance.specialDesignatorClasses.Contains(designatorType))
            {
                __instance.specialDesignatorClasses.Add(designatorType);
            }
        }
    }
}
