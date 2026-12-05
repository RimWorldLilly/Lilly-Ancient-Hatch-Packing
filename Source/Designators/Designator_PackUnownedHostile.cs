using RimWorld;
using UnityEngine;
using Verse;

namespace Lilly.AncientHatchPacking
{
    /// <summary>
    /// Architect > Orders에서 현재 보고 있는 맵의 포털을 이용해 무소유/적대 세력의 포장 가능 객체를 일괄 운반한다.
    /// </summary>
    public sealed class Designator_PackUnownedHostile : Designator
    {
        public Designator_PackUnownedHostile()
        {
            defaultLabel = "Lilly_AHP_PackUnownedHostile".Translate();
            defaultDesc = "Lilly_AHP_PackUnownedHostile_Desc".Translate();
            icon = ContentFinder<Texture2D>.Get("UI/Commands/ExitCave", true);
            Order = 1000f;
            isOrder = true;
        }

        /// <summary>
        /// 이 항목은 영역 지정 도구가 아니라 즉시 실행 명령이다.
        /// </summary>
        public override AcceptanceReport CanDesignateCell(IntVec3 loc)
        {
            return false;
        }

        /// <summary>
        /// 기본 도구 선택 동작을 하지 않고 버튼 클릭 즉시 일괄 포장을 실행한다.
        /// </summary>
        public override void ProcessInput(Event ev)
        {
            PortalPackingUtility.PackUnownedAndHostileObjects(Find.CurrentMap);
        }
    }
}
