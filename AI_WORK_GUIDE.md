# AI 작업 가이드

## 프로젝트
- 모드 이름: Lilly Ancient Hatch Packing
- PackageId: `lilly.ancienthatchpacking`
- Harmony ID: `lilly.ancienthatchpacking`
- 대상: RimWorld 1.7, Odyssey의 Ancient Hatch / Pocket Map Exit 기능

## 기능과 구현 지점
1. `PocketMapExit.GetGizmos` Postfix에서 `defName == "AncientHatchExit"`인 객체에 `일괄 포장`, `일괄 해킹`, `일괄 열기` Gizmo를 추가한다.
2. `Dialog_EnterPortal.DoBottomButtons` Postfix에서 바닐라 Reset 버튼 바로 오른쪽에 물품 최대 선택 버튼을 추가한다. Pawn 범주는 건드리지 않는다.
3. `PortalPackingUtility.PackEverything`은 `Dialog_EnterPortal.CalculateAndRecacheTransferables`와 `TryAccept`를 재사용한다. 이 두 메서드는 비공개이므로 `HarmonyLib.AccessTools`를 통해 접근한다.
4. 일괄 포장 전에 각 `TransferableOneWay.things`에서 현재 출구 및 모든 `PocketMapExit`를 제거한다. 빈 transferable은 삭제한다. 이 제외 처리는 다른 모드가 모든 객체를 포장 가능하게 만들거나 이전 저장된 포장 명단에 사다리가 들어 있어도 출구 자체를 포장하지 않게 하기 위한 필수 보호 로직이다.
5. 일괄 해킹은 현재 출구가 있는 포켓 맵의 `listerThings.AllThings`를 순회한다. `CompHackable`이 있고 아직 해킹되지 않았으며 잠금 상태가 아니고 `onlyRemotelyHackable == false`인 객체에 `HackNow()`를 호출한다. 이미 해킹된 대상, 잠금 상태 대상, 원격 전용 대상은 제외한다.
6. 일괄 열기는 동일한 포켓 맵에서 `IOpenable`을 구현하고 `CanOpen == true`인 객체에 `Open()`을 호출한다. `AllThings.ToList()` 스냅샷을 순회해 열기 처리 중 맵의 객체 목록이 바뀌어도 안전하게 한다.

## 원본 소스 확인
- https://github.com/RimWorldLilly/RimWorldLib/blob/main/Assembly-CSharp/RimWorld/PocketMapExit.cs
- https://github.com/RimWorldLilly/RimWorldLib/blob/main/Assembly-CSharp/RimWorld/Dialog_EnterPortal.cs
- https://github.com/RimWorldLilly/RimWorldLib/blob/main/Assembly-CSharp/RimWorld/MapPortal.cs
- https://github.com/RimWorldLilly/RimWorldLib/blob/main/Assembly-CSharp/RimWorld/TransferableOneWay.cs
- https://github.com/RimWorldLilly/RimWorldLib/blob/main/Assembly-CSharp/RimWorld/CompHackable.cs
- https://github.com/RimWorldLilly/RimWorldLib/blob/main/Assembly-CSharp/RimWorld/Building_Casket.cs
- https://github.com/RimWorldLilly/RimWorldLib/blob/main/Assembly-CSharp/RimWorld/IOpenable.cs
- https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD

## 빌드/경로 규칙
- C# 프로젝트와 코드는 `Source/`에 둔다.
- 게임에 설치되는 모드 루트는 저장소 루트다.
- `Build.bat`와 `Source/Mod.csproj`의 상대경로를 임의로 바꾸지 않는다.
- `Assembly-CSharp.dll`은 RimWorld 설치 루트에서 참조한다. `RimWorldWin64_Data/Managed` 경로를 기본값으로 사용하지 않는다.
- Harmony는 Steam Workshop의 `2009463077/1.7/Assemblies/0Harmony.dll`을 상대경로로 참조한다.
- 사용자 PC의 드라이브 문자나 절대경로를 코드/빌드 스크립트에 기록하지 않는다.

## 검증
- 이번 변경은 GitHub 원본 소스 분석을 기반으로 작성한다.
- 작업 환경에 대상 게임 DLL이 없으면 실제 컴파일/게임 테스트를 완료했다고 주장하지 않는다.
- 게임 내에서 출구 사다리 포장 제외, 일괄 해킹 후 관련 문/보안 객체의 상태, 일괄 열기 후 컨테이너 내용물 배출, 이탈 창의 물품 최대 선택을 확인한다.
