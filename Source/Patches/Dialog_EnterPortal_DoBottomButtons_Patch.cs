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
    /// Dialog_EnterPortal 하단의 초기화 버튼 오른쪽에 최대 선택 버튼 두 개를 추가한다.
    /// </summary>
    [HarmonyPatch(typeof(Dialog_EnterPortal), "DoBottomButtons")]
    internal static class Dialog_EnterPortal_DoBottomButtons_Patch
    {
        private const float ResetButtonWidth = 160f;
        private const float ButtonWidth = 120f;
        private const float ButtonHeight = 40f;
        private const float ButtonGap = 6f;
        private const float BottomOffset = 55f + 17f;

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

            // 초기화 버튼 오른쪽에 물품 버튼, 폰 버튼 순서로 배치한다.
            Rect itemsButtonRect = GetButtonRect(rect, 0);
            if (Widgets.ButtonText(itemsButtonRect, "Lilly_AHP_SelectAllItemsMax".Translate(), true, true, true, null))
            {
                SelectMaximum(transferables, selectPawns: false);
                SoundDefOf.Tick_High.PlayOneShotOnCamera(null);
            }

            Rect pawnsButtonRect = GetButtonRect(rect, 1);
            if (Widgets.ButtonText(pawnsButtonRect, "Lilly_AHP_SelectAllPawnsMax".Translate(), true, true, true, null))
            {
                SelectMaximum(transferables, selectPawns: true);
                SoundDefOf.Tick_High.PlayOneShotOnCamera(null);
            }
        }

        private static Rect GetButtonRect(Rect rect, int index)
        {
            float x = rect.width / 2f
                + ResetButtonWidth / 2f
                + ButtonGap
                + index * (ButtonWidth + ButtonGap);

            return new Rect(
                x,
                rect.height - BottomOffset,
                ButtonWidth,
                ButtonHeight);
        }

        /// <summary>
        /// 폰 여부에 따라 전송 목록을 구분하고 해당 그룹만 최대 전송 수량으로 설정한다.
        /// ThingCategory.Pawn에는 인간, 동물, 메카노이드 등 폰 계열이 포함된다.
        /// </summary>
        private static void SelectMaximum(
            List<TransferableOneWay> transferables,
            bool selectPawns)
        {
            foreach (TransferableOneWay transferable in transferables)
            {
                if (transferable == null ||
                    !transferable.HasAnyThing ||
                    transferable.ThingDef == null)
                {
                    continue;
                }

                bool isPawn = transferable.ThingDef.category == ThingCategory.Pawn;
                if (isPawn != selectPawns)
                {
                    continue;
                }

                transferable.AdjustTo(transferable.GetMaximumToTransfer());
            }
        }
    }
}
