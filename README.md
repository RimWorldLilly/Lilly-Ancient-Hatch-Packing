# Lilly Ancient Hatch Packing

RimWorld 1.7용 모드입니다. Odyssey의 고대 저장고 입구/출구와 포털 이탈 선택 창을 편리하게 사용할 수 있도록 합니다.

## 기능

- 고대 저장고 출구 객체에 일괄 포장 명령을 추가합니다. 바닐라 Dialog_EnterPortal의 대상 수집 및 승인 절차를 재사용해 이동 가능한 림과 물품을 최대치로 지정하고 운반을 시작합니다.
- 다른 모드가 모든 객체를 포장 가능하게 만들더라도 PocketMapExit 출구 객체는 포장 목록에서 제외합니다. 출구 사다리는 포장되지 않습니다.
- 출구 객체에 일괄 해킹 명령을 추가합니다. 현재 고대 저장고 지역에서 아직 해킹되지 않았고 잠금 상태가 아니며 원격 전용이 아닌 해킹 가능 객체를 즉시 해킹합니다.
- 출구 객체에 일괄 열기 명령을 추가합니다. 현재 고대 저장고 지역에서 IOpenable.CanOpen이 참인 객체를 모두 엽니다.
- 고대 저장고 입구 객체에 연결 지역 보관함 일괄 열기 명령을 추가합니다. 입구에 연결된 기존 포켓 맵에서 열 수 있는 보관함과 객체를 엽니다. 포켓 맵이 아직 없으면 새로 생성하지 않습니다.
- Architect의 명령(Orders) 분류에 일괄 포장 명령을 추가합니다. 버튼을 누른 시점에 현재 보고 있는 맵 전체를 대상으로 무소유/적대 세력 소유의 포장 가능 물체를 검색합니다. 저장 구역, 홈 영역 및 예약 여부에 따른 바닐라 후보 제한을 적용하지 않습니다. 고대 저장고 전용 출구 이름을 검사하지 않고 현재 맵의 MapPortal을 포장 목적지로 사용합니다. 이미 포장 작업이 진행 중인 포털을 우선하고, 그다음 PocketMapExit를 우선합니다. 맵에 MapPortal이 없으면 실제 운반 목적지가 없으므로 실행할 수 없습니다. 플레이어 소유 물체, 림, 포털 및 출구는 대상에서 제외합니다.
- 다른 모드가 포털 이탈 목록에 추가한 포장 가능 대상도 보존하고, ThingDef.EverHaulable인 무소유/적대 객체를 추가로 후보에 포함합니다.
- Dialog_EnterPortal 하단의 초기화 버튼 오른쪽에 모든 물품 최대 선택 버튼을 추가합니다. 이 버튼은 림 선택을 변경하지 않고 물품만 최대치로 선택합니다.

## 보관함 열기 기준

Building_Casket 및 Building_Crate 계열처럼 IOpenable을 구현하고 CanOpen이 참인 객체만 엽니다. 해킹이 필요한 보관함은 먼저 일괄 해킹을 실행해야 열 수 있습니다. 일반 장식용 폐허나 단순 저장 구조물처럼 열기 API가 없는 객체는 열기 대상이 아닙니다.

## 빌드

모드 루트에서 Build.bat을 실행합니다.

- 대상 프레임워크: net10.0
- 지원 SDK: .NET SDK 10 또는 11
- 게임 DLL: RimWorld 설치 루트의 Assembly-CSharp.dll
- Unity 참조: RimWorld 설치 루트의 UnityStubs.dll
- Harmony: Workshop의 Harmony 3.0 / 1.7 Assemblies 경로
- 프로젝트: Source/Mod.csproj
- 출력: Assemblies/LillyAncientHatchPacking.dll

Build.bat은 MSBuild에 넘길 게임 및 Harmony 경로를 절대경로로 정규화합니다. 프로젝트를 IDE에서 직접 빌드할 때도 Mod.csproj가 현재 프로젝트 위치를 기준으로 경로를 계산합니다.
