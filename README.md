# Lilly Ancient Hatch Packing

RimWorld 1.7 / Odyssey용 모드입니다.

## 기능

고대 저장고 이탈 창(`Dialog_EnterPortal`) 하단의 초기화 버튼 오른쪽에 최대치 선택 버튼 두 개를 추가합니다.

- **모든 물품 최대치**: 폰(Pawn)이 아닌 전송 항목을 각각 전송 가능한 최대 수량으로 설정합니다.
- **사람·동물 최대치**: 사람, 동물, 메카노이드 등 `ThingCategory.Pawn`에 속하는 폰 항목을 각각 전송 가능한 최대 수량으로 설정합니다.

두 버튼은 서로의 선택 상태를 변경하지 않습니다. 기존 바닐라 초기화 버튼은 그대로 유지합니다.

## 제외된 기능

이 모드는 위 두 버튼 기능만 제공합니다. 고대 저장고 입구/출구 Gizmo, 일괄 포장, 일괄 해킹, 일괄 열기 및 연결 지역 보관함 관련 기능은 포함하지 않습니다.

## 빌드

모드 루트에서 `Build.bat`을 실행합니다.

- 대상 프레임워크: `net10.0`
- 프로젝트: `Source/Mod.csproj`
- 출력: `Assemblies/LillyAncientHatchPacking.dll`
- 게임 DLL: RimWorld 설치 루트의 `Assembly-CSharp.dll`
- Unity 참조: RimWorld 설치 루트의 `UnityStubs.dll`
- Harmony: Workshop `2009463077/1.7/Assemblies/0Harmony.dll`

게임 DLL 경로는 RimWorld 설치 루트를 기준으로 사용하며 `RimWorldWin64_Data/Managed`를 기본 경로로 사용하지 않습니다.
