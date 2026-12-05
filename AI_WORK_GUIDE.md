# AI 작업 가이드

## 프로젝트
- 모드 이름: Lilly Ancient Hatch Packing
- PackageId: `lilly.ancienthatchpacking`
- Harmony ID: `lilly.ancienthatchpacking`
- 대상: RimWorld 1.7, Odyssey의 Ancient Hatch / Pocket Map Exit 기능

## 기능과 구현 지점
1. `PocketMapExit.GetGizmos` Postfix에서 `defName == "AncientHatchExit"`인 객체에 `일괄 포장` Gizmo를 추가한다.
2. `Dialog_EnterPortal.DoBottomButtons` Postfix에서 바닐라 Reset 버튼 바로 오른쪽에 물품 최대 선택 버튼을 추가한다.
3. `PortalPackingUtility`는 `Dialog_EnterPortal.CalculateAndRecacheTransferables`와 `TryAccept`를 재사용한다. 이 두 메서드는 비공개이므로 `HarmonyLib.AccessTools`를 통해 접근한다.
4. 출구 객체의 일괄 포장은 림과 물품을 모두 최대치로 설정하고 바닐라 승인 처리에 전달한다. 대화상자의 별도 버튼은 Pawn 범주를 제외한 물품만 최대치로 설정한다.

## 원본 소스 확인
- https://github.com/RimWorldLilly/RimWorldLib/blob/main/Assembly-CSharp/RimWorld/PocketMapExit.cs
- https://github.com/RimWorldLilly/RimWorldLib/blob/main/Assembly-CSharp/RimWorld/Dialog_EnterPortal.cs
- https://github.com/RimWorldLilly/RimWorldLib/blob/main/Assembly-CSharp/RimWorld/MapPortal.cs
- https://github.com/RimWorldLilly/RimWorldLib/blob/main/Assembly-CSharp/RimWorld/TransferableOneWay.cs
- https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD

## 빌드/경로 규칙
- C# 프로젝트와 코드는 `Source/`에 둔다.
- 게임에 설치되는 모드 루트는 저장소 루트다.
- `Build.bat`와 `Source/Mod.csproj`의 상대경로를 임의로 바꾸지 않는다.
- `Assembly-CSharp.dll`은 RimWorld 설치 루트에서 참조한다. `RimWorldWin64_Data/Managed` 경로를 기본값으로 사용하지 않는다.
- Harmony는 Steam Workshop의 `2009463077/1.7/Assemblies/0Harmony.dll`을 상대경로로 참조한다.
- 사용자 PC의 드라이브 문자나 절대경로를 코드/빌드 스크립트에 기록하지 않는다.

## 미검증 사항
- 이 작업 환경에는 대상 게임 설치 DLL을 연결하지 않았으므로 실제 컴파일 및 게임 내 동작 테스트는 수행하지 않았다.
- 다음 검증에서 출구 Gizmo 노출, 물품 선택량, 림의 운반 작업 시작, 진행 중인 포장 명단의 중복 여부를 확인한다.
