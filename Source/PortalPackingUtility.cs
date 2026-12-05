using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.Sound;

namespace Lilly.AncientHatchPacking
{
    /// <summary>
    /// Dialog_EnterPortal의 바닐라 초기화 및 승인 절차를 재사용해 모든 이동 가능 대상의 포장을 시작한다.
    /// 비공개 멤버는 해당 원본 클래스에 공개 API가 없어 Harmony AccessTools로 접근한다.
    /// </summary>
    internal static class PortalPackingUtility
    {
        private static readonly FieldInfo TransferablesField =
            AccessTools.Field(typeof(Dialog_EnterPortal), "transferables");

        private static readonly MethodInfo CalculateTransferablesMethod =
            AccessTools.Method(typeof(Dialog_EnterPortal), "CalculateAndRecacheTransferables");

        private static readonly MethodInfo TryAcceptMethod =
            AccessTools.Method(typeof(Dialog_EnterPortal), "TryAccept");

        public static void PackEverything(PocketMapExit exit)
        {
            if (exit == null || !exit.Spawned || exit.Map == null)
            {
                return;
            }

            if (TransferablesField == null || CalculateTransferablesMethod == null || TryAcceptMethod == null)
            {
                Log.Error("[Lilly Ancient Hatch Packing] Could not find Dialog_EnterPortal members required for bulk packing.");
                return;
            }

            try
            {
                // 바닐라와 동일하게 현재 포털에 남은 대상, 이동 가능한 림, 접근 가능한 물품을 수집한다.
                Dialog_EnterPortal dialog = new Dialog_EnterPortal(exit);
                CalculateTransferablesMethod.Invoke(dialog, null);

                var transferables = TransferablesField.GetValue(dialog) as List<TransferableOneWay>;
                if (transferables == null)
                {
                    Log.Error("[Lilly Ancient Hatch Packing] Dialog_EnterPortal did not create its transferable list.");
                    return;
                }

                // 자동 포장 명령은 실제 이탈 작업까지 시작해야 하므로 림과 물품 모두 최대치로 지정한다.
                foreach (TransferableOneWay transferable in transferables)
                {
                    if (transferable == null || !transferable.HasAnyThing)
                    {
                        continue;
                    }

                    transferable.AdjustTo(transferable.GetMaximumToTransfer());
                }

                object accepted = TryAcceptMethod.Invoke(dialog, null);
                if (accepted is bool success && success)
                {
                    SoundDefOf.Tick_High.PlayOneShotOnCamera(null);
                    Messages.Message(
                        "Lilly_AHP_PackingStarted".Translate(),
                        exit,
                        MessageTypeDefOf.PositiveEvent,
                        false);
                }
            }
            catch (TargetInvocationException exception)
            {
                Exception cause = exception.InnerException ?? exception;
                Log.Error("[Lilly Ancient Hatch Packing] Bulk packing failed: " + cause);
            }
            catch (Exception exception)
            {
                Log.Error("[Lilly Ancient Hatch Packing] Bulk packing failed: " + exception);
            }
        }
    }
}
