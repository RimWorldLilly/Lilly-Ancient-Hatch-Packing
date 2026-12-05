using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace Lilly.AncientHatchPacking.Patches
{
    /// <summary>
    /// 이탈 창의 초기화 버튼 오른쪽에 물품 최대 선택 버튼을 그린다.
    /// 림(Pawn)은 그대로 두고 바닐라 Items 탭과 동일한 기준으로 비-림 항목만 선택한다.
    /// </summary>
    [HarmonyPatch(typeof(Dialog_EnterPortal), "DoBottomButtons")]
    internal static class Dialog_EnterPortal_DoBottomButtons_Patch
    {
        private const float ButtonWidth = 160f;
        private const float ButtonHeight = 40f;
        private const float ButtonGap = 8f;

        private static readonly FieldInfo TransferablesField =
            AccessTools.Field(typeof(Dialog_EnterPortal), "transferables");

        private static void Postfix(Dialog_EnterPortal __instance, Rect rect)
        {
            List<TransferableOneWay> transferables =
                TransferablesField?.GetValue(__instance) as List<TransferableOneWay>;
            if (transferables == null)
            {
                return;
            }

            // 바닐라 Reset 버튼은 중앙 기준 x - 80에 배치되므로, 그 오른쪽에 8px 간격으로 둔다.
            Rect buttonRect = new Rect(
                rect.width / 2f + ButtonWidth / 2f + ButtonGap,
                rect.height - 55f - 17f,
                ButtonWidth,
                ButtonHeight);

            if (!Widgets.ButtonText(buttonRect, "Lilly_AHP_SelectAllItemsMax".Translate(), true, true, true, null))
            {
                return;
            }

            SoundDefOf.Tick_High.PlayOneShotOnCamera(null);
            foreach (TransferableOneWay transferable in transferables)
            {
                if (transferable == null || !transferable.HasAnyThing || transferable.ThingDef.category == ThingCategory.Pawn)
                {
                    continue;
                }

                transferable.AdjustTo(transferable.GetMaximumToTransfer());
            }
        }
    }
}
