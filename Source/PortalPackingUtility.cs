using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.Sound;

namespace Lilly.AncientHatchPacking
{
    /// <summary>
    /// 고대 저장고 입구/출구에서 포장, 해킹, 열기 작업을 일괄 실행한다.
    /// </summary>
    internal static class PortalPackingUtility
    {
        private static readonly FieldInfo TransferablesField =
            AccessTools.Field(typeof(Dialog_EnterPortal), "transferables");

        private static readonly MethodInfo CalculateTransferablesMethod =
            AccessTools.Method(typeof(Dialog_EnterPortal), "CalculateAndRecacheTransferables");

        private static readonly MethodInfo TryAcceptMethod =
            AccessTools.Method(typeof(Dialog_EnterPortal), "TryAccept");

        /// <summary>
        /// 바닐라의 포털 대상 수집과 승인 과정을 사용해 모든 이동 가능 대상의 운반을 시작한다.
        /// </summary>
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
                Dialog_EnterPortal dialog = new Dialog_EnterPortal(exit);
                CalculateTransferablesMethod.Invoke(dialog, null);

                var transferables = TransferablesField.GetValue(dialog) as List<TransferableOneWay>;
                if (transferables == null)
                {
                    Log.Error("[Lilly Ancient Hatch Packing] Dialog_EnterPortal did not create its transferable list.");
                    return;
                }

                // 다른 모드가 출구 사다리까지 포장 대상으로 추가하더라도 포장 명단에서 제거한다.
                for (int i = transferables.Count - 1; i >= 0; i--)
                {
                    TransferableOneWay transferable = transferables[i];
                    if (transferable == null)
                    {
                        transferables.RemoveAt(i);
                        continue;
                    }

                    transferable.things.RemoveAll(thing =>
                        thing == null || thing.Destroyed || thing == exit || thing is PocketMapExit);

                    if (!transferable.HasAnyThing)
                    {
                        transferables.RemoveAt(i);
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


        /// <summary>
        /// Architect > Orders에서 현재 맵의 무소유/적대 세력 소유 포장 가능 객체만 출구로 보낸다.
        /// </summary>
        public static void PackUnownedAndHostileObjects(Map map)
        {
            if (map == null)
            {
                Messages.Message(
                    "Lilly_AHP_PackUnownedHostile_NoExit".Translate(),
                    MessageTypeDefOf.RejectInput,
                    false);
                return;
            }

            PocketMapExit exit = map.listerThings.AllThings
                .OfType<PocketMapExit>()
                .FirstOrDefault(candidate =>
                    candidate.Spawned &&
                    candidate.Map == map &&
                    candidate.def != null &&
                    candidate.def.defName == "AncientHatchExit");

            if (exit == null)
            {
                Messages.Message(
                    "Lilly_AHP_PackUnownedHostile_NoExit".Translate(),
                    MessageTypeDefOf.RejectInput,
                    false);
                return;
            }

            if (TransferablesField == null || CalculateTransferablesMethod == null || TryAcceptMethod == null)
            {
                Log.Error("[Lilly Ancient Hatch Packing] Could not find Dialog_EnterPortal members required for Architect bulk packing.");
                return;
            }

            try
            {
                Dialog_EnterPortal dialog = new Dialog_EnterPortal(exit);
                CalculateTransferablesMethod.Invoke(dialog, null);

                var calculatedTransferables = TransferablesField.GetValue(dialog) as List<TransferableOneWay>;
                if (calculatedTransferables == null)
                {
                    Log.Error("[Lilly Ancient Hatch Packing] Dialog_EnterPortal did not create its transferable list.");
                    return;
                }

                // 포털이 이전 포장 대기 목록을 재사용하므로, 원본을 직접 수정하지 않도록 복제한다.
                List<TransferableOneWay> transferables = new List<TransferableOneWay>();
                foreach (TransferableOneWay original in calculatedTransferables)
                {
                    if (original == null || original.things == null || original.things.Count == 0)
                    {
                        continue;
                    }

                    TransferableOneWay copy = new TransferableOneWay();
                    copy.things.AddRange(original.things);
                    transferables.Add(copy);
                }
                TransferablesField.SetValue(dialog, transferables);

                // 다른 모드가 이미 포털 포장 후보에 추가한 무소유/적대 객체를 우선 보존한다.
                HashSet<Thing> packTargets = new HashSet<Thing>();
                foreach (TransferableOneWay transferable in transferables)
                {
                    if (transferable == null || transferable.things == null)
                    {
                        continue;
                    }

                    foreach (Thing thing in transferable.things)
                    {
                        if (IsUnownedOrHostilePackTarget(thing, map))
                        {
                            packTargets.Add(thing);
                        }
                    }
                }

                // 바닐라 후보 목록에서 빠진 무소유/적대 객체도 EverHaulable이면 추가한다.
                foreach (Thing thing in map.listerThings.AllThings.ToList())
                {
                    if (thing != null &&
                        thing.def != null &&
                        thing.def.EverHaulable &&
                        IsUnownedOrHostilePackTarget(thing, map))
                    {
                        packTargets.Add(thing);
                    }
                }

                // Pawn, 플레이어 소유/우호 세력 소유 객체, 포털 및 출구는 후보에서 제거한다.
                for (int i = transferables.Count - 1; i >= 0; i--)
                {
                    TransferableOneWay transferable = transferables[i];
                    if (transferable == null || transferable.things == null)
                    {
                        transferables.RemoveAt(i);
                        continue;
                    }

                    transferable.things.RemoveAll(thing => !packTargets.Contains(thing));
                    if (!transferable.HasAnyThing)
                    {
                        transferables.RemoveAt(i);
                    }
                }

                // 모드가 허용한 무소유/적대 객체를 바닐라 Transferable 방식으로 추가한다.
                foreach (Thing thing in packTargets)
                {
                    TransferableOneWay transferable =
                        TransferableUtility.TransferableMatching<TransferableOneWay>(
                            thing,
                            transferables,
                            TransferAsOneMode.PodsOrCaravanPacking);

                    if (transferable == null)
                    {
                        transferable = new TransferableOneWay();
                        transferables.Add(transferable);
                    }

                    if (!transferable.things.Contains(thing))
                    {
                        transferable.things.Add(thing);
                    }
                }

                for (int i = transferables.Count - 1; i >= 0; i--)
                {
                    TransferableOneWay transferable = transferables[i];
                    if (transferable == null || !transferable.HasAnyThing)
                    {
                        transferables.RemoveAt(i);
                        continue;
                    }

                    transferable.AdjustTo(transferable.GetMaximumToTransfer());
                }

                if (packTargets.Count == 0 || !transferables.Any(transferable => transferable.HasAnyThing))
                {
                    Messages.Message(
                        "Lilly_AHP_PackUnownedHostile_None".Translate(),
                        exit,
                        MessageTypeDefOf.RejectInput,
                        false);
                    return;
                }

                object accepted = TryAcceptMethod.Invoke(dialog, null);
                if (accepted is bool success && success)
                {
                    SoundDefOf.Tick_High.PlayOneShotOnCamera(null);
                    Messages.Message(
                        "Lilly_AHP_PackUnownedHostile_Complete".Translate(packTargets.Count),
                        exit,
                        MessageTypeDefOf.PositiveEvent,
                        false);
                }
            }
            catch (TargetInvocationException exception)
            {
                Exception cause = exception.InnerException ?? exception;
                Log.Error("[Lilly Ancient Hatch Packing] Architect bulk packing failed: " + cause);
            }
            catch (Exception exception)
            {
                Log.Error("[Lilly Ancient Hatch Packing] Architect bulk packing failed: " + exception);
            }
        }

        /// <summary>
        /// 무소유 또는 플레이어에게 적대적인 세력이 소유한 포장 가능 비-Pawn 객체인지 확인한다.
        /// </summary>
        private static bool IsUnownedOrHostilePackTarget(Thing thing, Map map)
        {
            if (thing == null ||
                thing.Destroyed ||
                !thing.Spawned ||
                thing.Map != map ||
                thing is Pawn ||
                thing is MapPortal ||
                thing is PocketMapExit ||
                thing.def == null)
            {
                return false;
            }

            return thing.Faction == null || thing.Faction.HostileTo(Faction.OfPlayer);
        }

        /// <summary>
        /// 현재 포켓 맵에 있는 일반 해킹 가능 객체를 즉시 해킹한다.
        /// 이미 해킹되었거나 잠금 상태이거나 원격 전용인 객체는 제외한다.
        /// </summary>
        public static void HackEverything(PocketMapExit exit)
        {
            if (exit == null || !exit.Spawned || exit.Map == null)
            {
                return;
            }

            int hackedCount = 0;
            List<Thing> things = exit.Map.listerThings.AllThings.ToList();

            foreach (Thing thing in things)
            {
                if (thing == null || thing.Destroyed || !thing.Spawned || thing is MapPortal)
                {
                    continue;
                }

                CompHackable hackable = thing.TryGetComp<CompHackable>();
                if (hackable == null ||
                    hackable.IsHacked ||
                    hackable.LockedOut ||
                    hackable.Props.onlyRemotelyHackable)
                {
                    continue;
                }

                hackable.HackNow();
                hackedCount++;
            }

            SoundDefOf.Tick_High.PlayOneShotOnCamera(null);
            if (hackedCount > 0)
            {
                Messages.Message(
                    "Lilly_AHP_HackAll_Complete".Translate(hackedCount),
                    exit,
                    MessageTypeDefOf.PositiveEvent,
                    false);
            }
            else
            {
                Messages.Message(
                    "Lilly_AHP_HackAll_None".Translate(),
                    exit,
                    MessageTypeDefOf.RejectInput,
                    false);
            }
        }

        /// <summary>
        /// 출구 사다리가 있는 포켓 맵에서 실제로 열 수 있는 객체를 모두 연다.
        /// </summary>
        public static void OpenEverything(PocketMapExit exit)
        {
            if (exit == null || !exit.Spawned || exit.Map == null)
            {
                return;
            }

            OpenEverything(exit.Map, exit);
        }

        /// <summary>
        /// 고대 저장고 입구에 연결된 기존 포켓 맵에서 실제로 열 수 있는 객체를 모두 연다.
        /// 새로운 포켓 맵을 생성하지 않는다.
        /// </summary>
        public static void OpenEverything(AncientHatch entrance)
        {
            if (entrance == null || !entrance.Spawned)
            {
                return;
            }

            Map pocketMap = entrance.PocketMap;
            if (pocketMap == null)
            {
                Messages.Message(
                    "Lilly_AHP_OpenAll_NoPocketMap".Translate(),
                    entrance,
                    MessageTypeDefOf.RejectInput,
                    false);
                return;
            }

            OpenEverything(pocketMap, entrance);
        }

        /// <summary>
        /// 지정 지역의 IOpenable 객체 중 CanOpen이 참인 객체를 모두 연다.
        /// Building_Casket 및 Building_Crate 계열 보관함도 이 경로로 처리된다.
        /// </summary>
        private static void OpenEverything(Map map, Thing messageTarget)
        {
            if (map == null)
            {
                return;
            }

            int openedCount = 0;
            List<Thing> things = map.listerThings.AllThings.ToList();

            foreach (Thing thing in things)
            {
                if (thing == null || thing.Destroyed || !thing.Spawned || thing is MapPortal)
                {
                    continue;
                }

                IOpenable openable = thing as IOpenable;
                if (openable == null || !openable.CanOpen)
                {
                    continue;
                }

                openable.Open();
                openedCount++;
            }

            SoundDefOf.Tick_High.PlayOneShotOnCamera(null);
            if (openedCount > 0)
            {
                Messages.Message(
                    "Lilly_AHP_OpenAll_Complete".Translate(openedCount),
                    messageTarget,
                    MessageTypeDefOf.PositiveEvent,
                    false);
            }
            else
            {
                Messages.Message(
                    "Lilly_AHP_OpenAll_None".Translate(),
                    messageTarget,
                    MessageTypeDefOf.RejectInput,
                    false);
            }
        }
    }
}
