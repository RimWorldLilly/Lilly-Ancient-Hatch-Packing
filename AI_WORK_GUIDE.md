# AI 작업 가이드

## 프로젝트
- 모드 이름: Lilly Ancient Hatch Packing
- PackageId: `lilly.ancienthatchpacking`
- Harmony ID: `lilly.ancienthatchpacking`
- 대상: RimWorld 1.7, Odyssey Ancient Hatch / Pocket Map Exit

## 기능과 구현 지점
1. `PocketMapExit.GetGizmos` Postfix에서 `defName == "AncientHatchExit"`인 객체에 일괄 포장, 일괄 해킹, 일괄 열기 Gizmo를 추가한다.
2. `AncientHatch.GetGizmos` Postfix에서 `defName == "AncientHatch"`인 입구 객체에 연결 지역 보관함 일괄 열기 Gizmo를 추가한다.
3. `Dialog_EnterPortal.DoBottomButtons` Postfix에서 초기화 버튼 오른쪽에 물품 최대 선택 버튼을 추가한다. Pawn 선택은 변경하지 않는다.
4. `PortalPackingUtility.PackEverything`은 바닐라 `Dialog_EnterPortal.CalculateAndRecacheTransferables`와 `TryAccept`를 재사용해 기존 포털 포장 선택 창과 같은 방식으로 모든 전송 가능 대상을 최대치로 선택한다. 이 경로에서 출구 및 모든 `PocketMapExit`는 목록에서 제거한다.
5. 출구의 일괄 해킹은 현재 포켓 맵의 `CompHackable` 중 미해킹/비잠금/비원격 대상을 `HackNow()`로 처리한다.
6. 출구 및 고대 저장고 입구의 일괄 열기는 공통 메서드를 사용한다. `IOpenable.CanOpen == true`인 객체에 `Open()`을 호출한다. 연결 지역 열기는 `AncientHatch.PocketMap`만 이용하며, `MapPortal.GetOtherMap()`으로 새 맵을 생성하지 않는다.

## 모드 분리
- Architect > Orders의 일괄 포장 명령은 독립 모드 `Lilly Bulk Pack & Hack`으로 이동했다.
- 이 모드에는 Architect 주문 등록용 `DesignationCategoryDef_ResolveReferences` 패치나 해당 Designator를 추가하지 않는다.
- 독립형 일괄 해킹 버튼도 새 모드에서 제공한다. 기존 모드의 일괄 해킹 Gizmo는 고대 저장고 출구에 붙는 전용 기능으로 유지한다.

## 빌드 경로 규칙
- C# 프로젝트와 코드는 `Source/`에 둔다.
- `Assembly-CSharp.dll`은 RimWorld 설치 루트에 있다. `RimWorldWin64_Data/Managed`를 기본 경로로 사용하지 않는다.
- `UnityStubs.dll`은 RimWorld 설치 루트에서 참조한다.
- Harmony는 Steam Workshop `2009463077/1.7/Assemblies/0Harmony.dll`을 사용한다.
- Build.bat은 모드 루트에서 실행한다. 게임 루트는 모드 폴더 기준 `..\.. `다.
- MSBuild에 넘기는 GameRoot와 HarmonyPath는 절대 경로로 정규화한다.
- SDK 10 또는 11로 `net10.0`을 빌드한다.

## 원본 소스
- https://github.com/RimWorldLilly/RimWorldLib/tree/main/Assembly-CSharp
- https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD

## 검증
- 게임 DLL이 없는 환경에서 실제 컴파일/인게임 테스트가 되었다고 주장하지 않는다.
- 테스트 시 AncientHatchExit의 포장/해킹/열기, AncientHatch 입구의 연결 지역 보관함 열기, 포털 포장 대기 목록과 출구 사다리 제외를 확인한다.
