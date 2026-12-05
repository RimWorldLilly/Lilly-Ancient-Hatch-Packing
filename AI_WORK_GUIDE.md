# AI 작업 가이드

## 프로젝트
- 모드 이름: Lilly Ancient Hatch Packing
- PackageId: `lilly.ancienthatchpacking`
- Harmony ID: `lilly.ancienthatchpacking`
- 대상: RimWorld 1.7 / Odyssey
- 버전: 1.8.0

## 유지할 기능
이 모드는 `Dialog_EnterPortal.DoBottomButtons`에 추가하는 두 개의 버튼만 제공한다.

1. `모든 물품 최대치`: `ThingCategory.Pawn`이 아닌 `TransferableOneWay`를 대상으로 `GetMaximumToTransfer()` 값을 `AdjustTo()`에 전달한다.
2. `사람·동물 최대치`: `ThingCategory.Pawn`인 `TransferableOneWay`만 대상으로 같은 최대 수량 설정을 적용한다. 사람, 동물, 메카노이드 등의 폰 계열이 여기에 포함된다.

두 버튼은 바닐라 초기화 버튼 오른쪽에 순서대로 배치하며, 서로의 선택 상태를 변경하지 않는다. 바닐라 초기화 버튼은 제거하거나 대체하지 않는다.

## 제거 원칙
- `AncientHatch.GetGizmos` 패치는 추가하지 않는다.
- `PocketMapExit.GetGizmos` 패치는 추가하지 않는다.
- 일괄 포장/해킹/열기 유틸리티를 추가하지 않는다.
- 이탈 창의 두 최대치 선택 버튼과 무관한 기능은 다시 넣지 않는다.
- 번역 키도 위 두 버튼에 필요한 키만 유지한다.

## 빌드 경로 규칙
- C# 프로젝트와 코드는 `Source/`에 둔다.
- `Assembly-CSharp.dll`은 RimWorld 설치 루트에 있다. `RimWorldWin64_Data/Managed`를 기본 경로로 사용하지 않는다.
- `UnityStubs.dll`은 RimWorld 설치 루트에서 참조한다.
- Harmony는 Steam Workshop `2009463077/1.7/Assemblies/0Harmony.dll`을 사용한다.
- 게임 루트는 프로젝트 위치를 기준으로 상대 경로 계산한다. 드라이브 문자를 하드코딩하지 않는다.
- SDK 10 또는 11로 `net10.0`을 빌드한다.

## 참고
- https://github.com/RimWorldLilly/RimWorldLib/tree/main/Assembly-CSharp
- https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD

## 검증
게임 DLL이 없는 환경에서 실제 컴파일 또는 인게임 테스트를 완료했다고 주장하지 않는다.
