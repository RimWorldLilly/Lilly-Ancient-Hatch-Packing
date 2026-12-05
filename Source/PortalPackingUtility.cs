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

            // 고대 저장고 전용 Def 검사를 하지 않는다.
            // 이미 포장 작업이 진행 중인 포털을 우선하고, 그다음 포켓 맵 출구를 우선한다.
            MapPortal portal = map.listerThings.AllThings
                .OfType<MapPortal>()
                .Where(candidate => candidate.Spawned && candidate.Map == map)
                .OrderByDescending(candidate => candidate.LoadInProgress)
                .ThenBy(candidate => candidate is PocketMapExit ? 0 : 1)
                .FirstOrDefault();

            if (portal == null)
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
                // 바닐라 및 다른 모드가 추가한 후보를 보조로 읽되, 이 목록만으로 대상을 제한하지 않는다.
                Dialog_EnterPortal dialog = new Dialog_EnterPortal(portal);
                CalculateTransferablesMethod.Invoke(dialog, null);

                var calculatedTransferables = TransferablesField.GetValue(dialog) as List<TransferableOneWay>;
                if (calculatedTransferables == null)
                {
                    Log.Error("[Lilly Ancient Hatch Packing] Dialog_EnterPortal did not create its transferable list.");
                    return;
                }

                // 바닐라의 제한된 후보 목록을 직접 수정하지 않고, 새 목록을 만들어 최종 후보를 구성한다.
                List<TransferableOneWay> transferables = new List<TransferableOneWay>();
                TransferablesField.SetValue(dialog, transferables);

                HashSet<Thing> packTargets = new HashSet<Thing>();

                // 다른 모드가 별도로 포장 가능하게 만든 객체와 기존 포장 대기 대상을 보존한다.
                foreach (TransferableOneWay original in calculatedTransferables)
                {
                    if (original == null || original.things == null)
                    {
                        continue;
                    }

                    foreach (Thing thing in original.things)
                    {
                        if (IsUnownedOrHostilePackTarget(thing, map))
                        {
                            packTargets.Add(thing);
                        }
                    }
                }

                // 현재 맵 전체를 직접 검색한다. 저장 구역, 홈 영역, 예약 여부에 따른 바닐라 후보 제한을 적용하지 않는다.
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

                // 모든 후보를 바닐라 Transferable 형식으로 묶는다.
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

                foreach (TransferableOneWay transferable in transferables)
                {
                    transferable.AdjustTo(transferable.GetMaximumToTransfer());
                }

                if (packTargets.Count == 0 || !transferables.Any(transferable => transferable.HasAnyThing))
                {
                    Messages.Message(
                        "Lilly_AHP_PackUnownedHostile_None".Translate(),
                        portal,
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
                        portal,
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
