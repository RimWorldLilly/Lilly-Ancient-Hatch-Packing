# AI 작업 가이드

## 프로젝트
- 모드 이름: Lilly Ancient Hatch Packing
- PackageId: `lilly.ancienthatchpacking`
- Harmony ID: `lilly.ancienthatchpacking`
- 대상: RimWorld 1.7, Odyssey의 Ancient Hatch / Pocket Map Exit 기능

## 기능과 구현 지점
1. `PocketMapExit.GetGizmos` Postfix에서 `defName == "AncientHatchExit"`인 객체에 `일괄 포장`, `일괄 해킹`, `일괄 열기` Gizmo를 추가한다.
2. `AncientHatch.GetGizmos` Postfix에서 `defName == "AncientHatch"`인 입구 객체에 `연결 지역 보관함 일괄 열기` Gizmo를 추가한다.
3. 입구의 보관함 일괄 열기는 `AncientHatch.PocketMap`으로 이미 연결된 포켓 맵만 가져온다. `MapPortal.GetOtherMap()`은 맵을 새로 생성할 수 있으므로 사용하지 않는다.
4. 두 위치의 일괄 열기는 공통 메서드를 사용한다. 지정한 맵의 `listerThings.AllThings` 스냅샷에서 `IOpenable`을 구현하고 `CanOpen == true`인 객체에 `Open()`을 호출한다. `Building_Casket` 및 `Building_Crate` 계열 보관함을 포함한다.
5. `Dialog_EnterPortal.DoBottomButtons` Postfix에서 바닐라 Reset 버튼 바로 오른쪽에 물품 최대 선택 버튼을 추가한다. Pawn 범주는 건드리지 않는다.
6. `PortalPackingUtility.PackEverything`은 `Dialog_EnterPortal.CalculateAndRecacheTransferables`와 `TryAccept`를 재사용한다. 이 두 메서드는 비공개이므로 `HarmonyLib.AccessTools`를 통해 접근한다.
7. 일괄 포장 전에 각 `TransferableOneWay.things`에서 현재 출구 및 모든 `PocketMapExit`를 제거한다. 빈 transferable은 삭제한다. 다른 모드가 모든 객체를 포장 가능하게 만들더라도 출구 사다리는 포장하지 않는다.
8. 일괄 해킹은 현재 출구가 있는 포켓 맵의 `listerThings.AllThings`를 순회한다. `CompHackable`이 있고 아직 해킹되지 않았으며 잠금 상태가 아니고 `onlyRemotelyHackable == false`인 객체에 `HackNow()`를 호출한다.

## 빌드 경로 규칙
- C# 프로젝트와 코드는 `Source/`에 둔다.
- `Assembly-CSharp.dll`은 RimWorld 설치 루트에 있다. `RimWorldWin64_Data/Managed`를 기본 경로로 사용하지 않는다.
- `UnityStubs.dll`은 RimWorld 설치 루트에서 참조한다.
- Harmony는 Steam Workshop의 `2009463077/1.7/Assemblies/0Harmony.dll`을 사용한다.
- `Build.bat`은 모드 루트에서 실행한다. 게임 루트는 모드 폴더 기준 `..\.. `다.
- 중요: `Build.bat`에서 `GameRoot`와 `HarmonyPath`를 MSBuild에 넘길 때 반드시 절대경로로 정규화한다. 상대경로 HintPath는 프로젝트 디렉터리(`Source/`) 기준으로 해석되어 잘못된 DLL을 가리킬 수 있다.
- `Mod.csproj` 단독 빌드의 기본 GameRoot도 `MSBuildProjectDirectory`에서 세 단계 위를 정규화해 계산한다.
- SDK 10 또는 11을 사용해 `net10.0`을 빌드할 수 있다. 사용자의 SDK가 달라도 경로를 절대경로로 하드코딩하지 않는다.

## 원본 소스 확인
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
- 테스트 시 DLL 경로 확인, 출구 사다리 포장 제외, 입구의 연결 지역에서 보관함 열기, 해킹 후 보안 보관함 열기, 이탈 창의 물품 최대 선택을 확인한다.
