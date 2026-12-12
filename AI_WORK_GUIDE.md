# AI Work Guide — Lilly Pawn Load Recovery

**작업 전 필독:** 먼저 이 문서를 읽고, 이어서 [RimWorldModBase README.MD](https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD)를 읽는다. 공통 경로·빌드·버전·CHANGELOG 규칙은 베이스 README를 따른다.

## 프로젝트 개요

- 모드명: Lilly Pawn Load Recovery
- PackageId: `Lilly.PawnLoadRecovery`
- 대상: RimWorld 1.7
- Harmony ID: `Lilly.PawnLoadRecovery`
- 프로젝트: `Source/Lilly.PawnLoadRecovery.csproj`
- 빌드 스크립트: 루트 `Build.bat`
- DLL 출력: `Assemblies/Lilly.PawnLoadRecovery.dll`
- Lilly Battle Log Safety의 누락 전투로그 참조 처리 및 기록 중지 기능을 통합한 프로젝트다. 기존 BattleLogSafety 모드와 함께 설치하지 않도록 안내한다.

## 주요 파일

- `Source/Patches.cs`: 선택적 누락 참조 처리, 선택적 BattleLog/관계/기억 미로딩, invalid LookTargets 정리, stale Job think-node key, 외형/의복 tracker 복구.
- `Source/RecoveryHelpers.cs`: Scribe 로딩 단계 판별, 선택한 데이터 묶음 초기화, 필드 접근 및 그래픽 갱신 보조 코드.
- `Source/PawnLoadRecoverySettings.cs`: 복구/미로딩 기능별 설정.
- `Source/PawnLoadRecoveryMod.cs`: 모드 진입점 및 Harmony 초기화.
- `About/About.xml`: 모드 메타데이터.

## 선택적 미로딩 설계

다음 옵션은 모두 기본 꺼짐이며, Scribe의 세 로딩 단계(LoadingVars, ResolvingCrossRefs, PostLoadInit)에서 해당 객체의 ExposeData 호출을 건너뛴다. Saving 단계에서는 원래 ExposeData가 실행되어, 비워진 데이터가 이후 저장에 반영된다.

- BattleLog: `BattleLog.battles`를 빈 목록으로 초기화한다. `Pawn_RecordsTracker.battleActive`의 별도 참조도 null 처리하고 `battleExitTick`을 초기화한다.
- Pawn relationships: 전역 `RelationshipRecords.records` 사전과 `directRelations`, `virtualRelations`, `pregnancyApproaches`, `pawnsWithDirectRelationsWithMe`, 가족 관계 캐시를 비운다. `everSeenByPlayer`, `canGetRescuedThought`, `nextMarriageNameChange`, `hidePawnRelations`는 원래 Scribe 필드 키를 유지해 계속 로드한다. 관계 처리 상태인 `romanceEnableTick`은 초기화한다. `relativeInvolvedInRescueQuest`는 관계/상대 Pawn 연결이므로 로딩하지 않는다.
- Pawn memories: `MemoryThoughtHandler.memories`와 임시 목록을 비운다. 생성자에서 전달된 `pawn` 소유자 참조는 유지한다.

미로딩 중 필드가 예상 형식과 맞지 않거나 Reflection 필드를 얻을 수 없는 경우 원본 ExposeData를 실행하도록 fail-open 처리한다. 광범위한 Scribe API를 가로채거나 전체 세이브 로딩을 생략하는 패치는 추가하지 않는다.

## 안전 설계 원칙

- 전역 Pawn/Thing 참조를 무조건 null 처리하지 않는다. 현재 Scribe 부모와 참조 generic type이 선택한 저장 데이터 영역에 해당할 때만 처리한다.
- BattleLogEntry는 런타임 클래스명 `BattleLogEntry_` 접두사로 판별한다.
- 누락된 LookTargets Thing만 null 처리하고, PostLoadInit에서 유효하지 않은 타깃 항목만 제거한다.
- 잘못된 사회적 기억만 제거한다. 일반 기억은 유지한다. 전체 기억 미로딩 옵션이 켜진 경우에는 관련 정리 패치를 적용하지 않는다.
- 오래된 think-node 링크만 초기화한다. Job과 작업 대상은 삭제하지 않는다.
- HairDef/HeadTypeDef의 바닐라 복구 로직을 덮어쓰지 않는다. bodyType이 null인 경우에만 기본값을 채운다.
- apparel owner가 null일 때만 빈 컨테이너를 만든다. 사라진 장비를 추측해서 만들지 않는다.
- 미로딩 옵션은 사용자가 선택한 데이터 범위에만 적용하며 기본값은 모두 꺼짐이다.
- 예외를 광범위하게 삼키거나 전체 저장 로딩 예외를 무시하는 패치를 추가하지 않는다.

## 알려진 제한 / 미검증 사항

- 실제 RimWorld 1.7 게임 DLL과 Harmony DLL을 이용한 컴파일 및 게임 로딩 테스트가 필요하다.
- Harmony 패치 대상과 Reflection 필드명은 RimWorldLib 1.7 참조 소스에 맞춰 작성했지만, 실행 중인 게임 어셈블리에서 확인해야 한다.
- 미로딩 옵션을 켠 상태로 저장하면 해당 데이터는 저장 파일에서도 제거된다. 사용 전 백업을 권장한다.
- 선택적 관계 미로딩은 Pawn의 가족/연인/친구/유대 관계와 전역 `RelationshipRecords` 기록을 제거한다. Pawn memories 미로딩은 기분 기억을 포함한 Thought_Memory를 제거한다.
- Def 또는 텍스처 리소스 자체가 사라진 문제는 해당 리소스를 제공하는 모드를 복구해야 한다.
