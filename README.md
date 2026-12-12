# Lilly Pawn Load Recovery

RimWorld 1.7 전용 Pawn 및 세이브 데이터 로딩 복구 모드. 기존 **Lilly Battle Log Safety** 기능을 통합했다.

## 목적

세이브 로딩 중 사라진 참조와 일부 누락된 Pawn tracker 데이터를 제한적으로 정리한다. 또한 선택한 과거 데이터 묶음을 로딩 단계에서 건너뛸 수 있다. 게임 상태 전체의 로딩을 무차별적으로 생략하는 모드는 아니다.

## 언어 지원

모드 설정 화면은 게임 언어에 따라 한국어 또는 영어로 표시된다. 한국어 번역은 `Languages/Korean/Keyed/PawnLoadRecovery.xml`, 영어 기본 번역은 `Languages/English/Keyed/PawnLoadRecovery.xml`에서 관리한다.

## 기능

### 누락 참조 복구

1. **모든 BattleLogEntry 계열의 누락 Pawn 참조 처리**
   - 현재 Scribe 부모의 런타임 클래스명이 `BattleLogEntry_`로 시작하는 경우에만 적용한다.
   - 대상 Pawn이 존재하지 않을 때만 해당 참조를 null로 처리하고 바닐라 경고를 생략한다.
   - 바닐라 및 다른 모드가 추가한 `BattleLogEntry_*` 유형을 자동으로 처리한다.

2. **Thought_Memory의 누락 Pawn 참조 처리**
   - `Thought_Memory`가 현재 Scribe 부모일 때만 누락 Pawn 참조를 null로 처리한다.
   - 전투로그, Pawn tracker, 다른 저장 데이터의 Pawn 참조는 변경하지 않는다.

3. **LookTargets의 누락 Thing 참조 처리**
   - `LookTargets` 로딩 중 사라진 Thing 참조만 null로 취급한다.
   - 교차 참조 처리 후 유효하지 않은 타깃 항목을 정리한다. 정상적인 Thing, 맵 좌표, 월드 타일 타깃은 유지한다.

4. **상대 Pawn이 사라진 사회적 기억 정리**
   - 로딩 후 `Thought_MemorySocial`의 `otherPawn`이 null인 항목만 제거한다.
   - 일반 기억이나 정상적인 사회적 기억은 유지한다.

5. **사라진 ThinkNode 연결 정리**
   - 저장된 Job think-node key가 현재 ThinkTree에서 발견되지 않을 때만 해당 key와 노드 연결을 비운다.
   - Job 자체, 작업 대상, 작업 큐는 삭제하지 않는다.

6. **Pawn 외형 및 의복 Tracker 복구**
   - `bodyType`이 로딩 후에도 null일 때만 성별/발달 단계에 맞는 기본값을 지정한다.
   - HairDef와 HeadTypeDef는 바닐라의 기존 복구 동작을 유지한다.
   - 의복 소유 컨테이너가 누락된 경우에만 빈 컨테이너를 만든다. 실제 의복 아이템을 추측해 재생성하지 않는다.
   - 복구가 발생한 Pawn은 그래픽 캐시를 갱신한다.

### 선택적 세이브 데이터 미로딩

아래 세 옵션은 **기본적으로 꺼져 있다**. 켜면 현재 로드하는 세이브에서 해당 데이터 섹션을 Scribe 로딩 단계부터 건너뛴다.

- **전투기록 미로딩**: `BattleLog`의 기존 기록을 읽지 않는다. Pawn 기록부에 남은 활성 Battle 참조도 null/비활성으로 정리한다. 미로딩 후 새 전투기록은 별도 설정으로 막지 않는 한 다시 생성된다.
- **Pawn 관계 미로딩**: Pawn의 직접·가상 관계와 임신 접근 방식 연결, 역방향 관계 캐시뿐 아니라 전역 `RelationshipRecords` 기록도 읽지 않는다. 관계 이외의 트래커 설정 값은 계속 읽는다.
- **Pawn 기억 미로딩**: `Thought_Memory` 목록을 읽지 않는다. 사회적 기억뿐 아니라 기분·상태 등에 쓰이는 모든 Pawn 기억이 포함된다.

선택적으로 미로딩한 데이터는 게임 내에서 복구되지 않는다. 세이브 파일은 로딩만으로 즉시 수정되지 않지만, 이 상태로 저장하면 생략한 데이터가 저장 파일에서도 사라진다. 사용 전 세이브 백업을 권장한다.

### 기타 전투로그 설정

- **새 전투로그 기록 중지**: `BattleLog.Add`를 차단한다. 과거 전투기록은 유지한다. 단, 위의 전투기록 미로딩 옵션을 켠 경우에는 불러온 과거 기록이 이미 비어 있다.

각 복구 및 미로딩 기능은 모드 설정에서 개별적으로 켜고 끌 수 있다.

## 기존 Lilly Battle Log Safety 사용 시

Battle Log Safety 기능은 이 모드에 통합되었다. 두 모드를 동시에 활성화하지 말고, 기존 `Lilly.BattleLogSafety` 모드는 비활성화하거나 제거한다. 통합된 모드에서는 BattleLogEntry 누락 Pawn 참조 처리와 새 전투로그 기록 중지 설정을 계속 사용할 수 있다.

## 확인된 한계

- `Could not resolve reference ... Thought_MemorySocial`은 사회적 기억의 상대 Pawn을 찾지 못한 상황이다. 해당 경고만으로 Pawn의 머리카락이나 의복 로딩이 중단되었다고 볼 수는 없다.
- `Could not find think node with key ...`는 저장 당시 Job이 사용하던 AI think-tree 노드를 현재 트리에서 찾지 못했다는 뜻이다. 이 모드는 잘못된 연결만 해제한다.
- `LookTargets` 정리는 사라진 Thing 타깃을 비활성화할 뿐, 원래 Thing을 복원하지 않는다.
- 모드 제거로 Apparel Def, HairDef, HeadTypeDef, BodyTypeDef 또는 그래픽 텍스처가 사라진 경우 원본 리소스를 자동으로 복원할 수 없다.
- 관계 미로딩은 Pawn의 관계 목록과 전역 `RelationshipRecords` 기록을 비우므로 가족/연인/친구/동물 유대 및 과거 관계 기록 기능에 영향을 준다.
- 기억 미로딩은 모든 Pawn의 기억을 비우므로 기억에 의존하는 기분 효과와 관련 기능에 영향을 준다.
- 미로딩 옵션은 선택한 데이터 유형에만 적용한다. 다른 tracker나 게임 시스템을 통째로 건너뛰는 범용 옵션은 의도적으로 제공하지 않는다.

## 설치 및 빌드

1. 이 저장소를 `RimWorld/Mods/Lilly.PawnLoadRecovery`에 둔다.
2. `Build.bat`을 실행한다.
3. `Assemblies/Lilly.PawnLoadRecovery.dll` 생성 여부를 확인한다.
4. 게임에서 모드를 활성화한다.

빌드 환경은 RimWorld 1.7, .NET SDK 10, Harmony 3.0이다. `Assembly-CSharp.dll`과 `UnityStubs.dll`은 RimWorld 게임 루트에서 참조한다. Harmony는 Workshop `2009463077/1.7/Assemblies/0Harmony.dll`을 참조한다. 경로는 모드 위치 기준 상대경로로 계산하며 `RimWorldWin64_Data/Managed`와 `UnityEngine.CoreModule.dll`을 사용하지 않는다.

공통 개발 규칙: [RimWorldModBase README](https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD)
