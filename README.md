# Lilly Ancient Hatch Packing

RimWorld 1.7용 모드입니다. Odyssey의 고대 저장고 출구(`AncientHatchExit`)와 포털 이탈 선택 창을 편리하게 사용할 수 있도록 합니다.

## 기능

- 고대 저장고 출구 객체에 `일괄 포장` 명령을 추가합니다. 바닐라 `Dialog_EnterPortal`의 대상 수집 및 승인 절차를 재사용해 이동 가능한 림과 물품을 최대치로 지정하고 운반을 시작합니다.
- 다른 모드가 모든 객체를 포장 가능하게 만들더라도 `PocketMapExit` 출구 객체는 포장 목록에서 제외합니다. 현재 출구 사다리뿐 아니라 잘못 남아 있던 출구 객체도 포장 명단에서 제거합니다.
- 출구 객체에 `일괄 해킹` 명령을 추가합니다. 현재 고대 저장고 지역에서 아직 해킹되지 않았고 잠금 상태가 아니며 원격 전용이 아닌 해킹 가능 객체를 즉시 해킹합니다.
- 출구 객체에 `일괄 열기` 명령을 추가합니다. 현재 고대 저장고 지역에서 `IOpenable.CanOpen`이 참인 객체를 모두 엽니다.
- `Dialog_EnterPortal` 하단의 `초기화` 버튼 오른쪽에 `모든 물품 최대 선택` 버튼을 추가합니다. 이 버튼은 림 선택을 변경하지 않고 물품만 최대치로 선택합니다.

## 빌드

모드 루트에서 `Build.bat`을 실행합니다. 기본 템플릿의 상대경로 규칙을 유지합니다.

- 게임 DLL: RimWorld 설치 루트의 `Assembly-CSharp.dll`
- Unity 참조: RimWorld 설치 루트의 `UnityStubs.dll`
- Harmony: Workshop의 Harmony 3.0 / 1.7 Assemblies 경로
- 프로젝트: `Source/Mod.csproj`
- 출력: `Assemblies/LillyAncientHatchPacking.dll`

## 참고한 원본 타입

- `RimWorld.PocketMapExit` (`AncientHatchExit` ThingDef가 사용하는 출구 객체)
- `RimWorld.Dialog_EnterPortal` (출구 이탈 선택 창)
- `RimWorld.TransferableOneWay` (선택 수량 조정)
- `RimWorld.CompHackable` (즉시 해킹 처리)
- `RimWorld.IOpenable` (열기 가능 여부 및 열기 처리)
