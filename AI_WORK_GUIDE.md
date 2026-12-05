# AI 작업 가이드

## 프로젝트
- 모드 이름: Lilly Ancient Hatch Packing
- PackageId: lilly.ancienthatchpacking
- Harmony ID: lilly.ancienthatchpacking
- 대상: RimWorld 1.7, Odyssey의 Ancient Hatch / Pocket Map Exit 기능

## 기능과 구현 지점
1. PocketMapExit.GetGizmos Postfix에서 defName == "AncientHatchExit"인 객체에 일괄 포장, 일괄 해킹, 일괄 열기 Gizmo를 추가한다.
2. AncientHatch.GetGizmos Postfix에서 defName == "AncientHatch"인 입구 객체에 연결 지역 보관함 일괄 열기 Gizmo를 추가한다.
3. DesignationCategoryDef.ResolveReferences Prefix에서 defName == "Orders"인 Architect 명령 분류의 specialDesignatorClasses에 Designator_PackUnownedHostile을 추가한다. 그러면 바닐라 ResolveDesignators가 해당 버튼을 Architect > Orders에 생성한다.
4. Designator_PackUnownedHostile.ProcessInput은 기본 도구 선택 동작을 하지 않고 즉시 PortalPackingUtility.PackUnownedAndHostileObjects(Find.CurrentMap)를 실행한다.
5. Architect 일괄 포장은 버튼을 누른 시점의 Find.CurrentMap에서 MapPortal을 찾는다. AncientHatchExit 또는 다른 특정 Def 이름을 요구하지 않는다. 이미 LoadInProgress인 포털을 우선하고, 그다음 PocketMapExit를 우선한다. 현재 맵에 MapPortal이 전혀 없으면 포장 작업을 받을 목적지가 없으므로 안내 메시지를 표시한다. Dialog_EnterPortal의 기존 후보는 다른 모드가 추가한 특수 포장 대상 및 기존 대기 항목을 보존하는 보조 자료로만 사용하고, 바닐라 후보 범위로 최종 대상을 제한하지 않는다.
6. map.listerThings.AllThings를 직접 순회해 ThingDef.EverHaulable인 현재 맵의 모든 객체를 검색한다. 저장 구역/홈 영역/예약 여부의 바닐라 후보 필터를 적용하지 않는다. Faction이 null이거나 Faction.HostileTo(Faction.OfPlayer)인 객체만 남기며, 플레이어 소유/우호 세력 객체, Pawn, MapPortal, PocketMapExit는 제외한다. 기존 Dialog 후보에 다른 모드가 추가한 대상은 위 조건을 통과하면 함께 보존한다.
7. 각 TransferableOneWay를 최대치로 조정한 후 바닐라 Dialog_EnterPortal.TryAccept를 실행해 출구의 포장 대기 목록과 운반 작업을 갱신한다.
8. 입구의 보관함 일괄 열기는 AncientHatch.PocketMap으로 이미 연결된 포켓 맵만 가져온다. MapPortal.GetOtherMap()은 맵을 새로 생성할 수 있으므로 사용하지 않는다.
9. 두 위치의 일괄 열기는 공통 메서드를 사용한다. 지정한 맵의 listerThings.AllThings 스냅샷에서 IOpenable을 구현하고 CanOpen == true인 객체에 Open()을 호출한다. Building_Casket 및 Building_Crate 계열 보관함을 포함한다.
10. Dialog_EnterPortal.DoBottomButtons Postfix에서 바닐라 Reset 버튼 바로 오른쪽에 물품 최대 선택 버튼을 추가한다. Pawn 범주는 건드리지 않는다.
11. PortalPackingUtility.PackEverything은 Dialog_EnterPortal.CalculateAndRecacheTransferables와 TryAccept를 재사용한다. 이 두 메서드는 비공개이므로 HarmonyLib.AccessTools를 통해 접근한다.
12. 모든 포장 경로에서 현재 출구 및 모든 PocketMapExit를 포장 명단에서 제거한다. Architect 명령은 추가로 모든 MapPortal 객체도 제외한다.

## 빌드 경로 규칙
- C# 프로젝트와 코드는 Source/에 둔다.
- Assembly-CSharp.dll은 RimWorld 설치 루트에 있다. RimWorldWin64_Data/Managed를 기본 경로로 사용하지 않는다.
- UnityStubs.dll은 RimWorld 설치 루트에서 참조한다.
- Harmony는 Steam Workshop의 2009463077/1.7/Assemblies/0Harmony.dll을 사용한다.
- Build.bat은 모드 루트에서 실행한다. 게임 루트는 모드 폴더 기준 ..\.. 다.
- 중요: Build.bat에서 GameRoot와 HarmonyPath를 MSBuild에 넘길 때 반드시 절대경로로 정규화한다. 상대경로 HintPath는 프로젝트 디렉터리(Source/) 기준으로 해석되어 잘못된 DLL을 가리킬 수 있다.
- Mod.csproj 단독 빌드의 기본 GameRoot도 MSBuildProjectDirectory에서 세 단계 위를 정규화해 계산한다.
- SDK 10 또는 11을 사용해 net10.0을 빌드할 수 있다. 사용자의 SDK가 달라도 경로를 절대경로로 하드코딩하지 않는다.

## 원본 소스 확인
- https://github.com/RimWorldLilly/RimWorldLib/blob/main/Assembly-CSharp/Verse/DesignationCategoryDef.cs
- https://github.com/RimWorldLilly/RimWorldLib/blob/main/Assembly-CSharp/RimWorld/ArchitectCategoryTab.cs
- https://github.com/RimWorldLilly/RimWorldLib/blob/main/Assembly-CSharp/RimWorld/PocketMapExit.cs
- https://github.com/RimWorldLilly/RimWorldLib/blob/main/Assembly-CSharp/RimWorld/AncientHatch.cs
- https://github.com/RimWorldLilly/RimWorldLib/blob/main/Assembly-CSharp/RimWorld/MapPortal.cs
- https://github.com/RimWorldLilly/RimWorldLib/blob/main/Assembly-CSharp/RimWorld/Dialog_EnterPortal.cs
- https://github.com/RimWorldLilly/RimWorldLib/blob/main/Assembly-CSharp/RimWorld/TransferableOneWay.cs
- https://github.com/RimWorldLilly/RimWorldLib/blob/main/Assembly-CSharp/RimWorld/CompHackable.cs
- https://github.com/RimWorldLilly/RimWorldLib/blob/main/Assembly-CSharp/RimWorld/Building_Casket.cs
- https://github.com/RimWorldLilly/RimWorldLib/blob/main/Assembly-CSharp/RimWorld/IOpenable.cs
- https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD

## 검증
- 이번 작업에서는 실제 GitHub 원본 API를 확인하고 코드를 갱신한다.
- 작업 환경에 대상 게임 DLL이 없으면 실제 컴파일/게임 테스트를 완료했다고 주장하지 않는다.
- 테스트 시 Architect > Orders 명령 표시, 무소유/적대 세력 객체 포함, 플레이어 소유 객체 및 Pawn 제외, 출구 사다리/포털 제외, 실제로 포장/운반되는지, 해킹 후 보안 보관함 열기, 입구의 연결 지역 보관함 열기를 확인한다.
