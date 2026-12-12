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

## 주요 파일

- `Source/Patches.cs`: 누락된 social-memory Pawn 참조, invalid social memory, stale Job think-node key, 외형/의복 tracker 복구 패치.
- `Source/RecoveryHelpers.cs`: 필드 접근 및 그래픽 갱신 보조 코드.
- `Source/PawnLoadRecoverySettings.cs`: 복구 항목별 설정.
- `Source/PawnLoadRecoveryMod.cs`: 모드 진입점 및 Harmony 초기화.
- `About/About.xml`: 모드 메타데이터.

## 안전 설계 원칙

- 전역 Pawn 참조를 무조건 null 처리하지 않는다. `Thought_Memory`가 현재 Scribe 부모일 때만 누락 참조를 완화한다.
- 잘못된 사회적 기억만 제거한다. 일반 기억은 유지한다.
- 오래된 think-node 링크만 초기화한다. Job과 작업 대상은 삭제하지 않는다.
- HairDef/HeadTypeDef의 바닐라 복구 로직을 덮어쓰지 않는다. bodyType이 null인 경우에만 기본값을 채운다.
- apparel owner가 null일 때만 빈 컨테이너를 만든다. 사라진 장비를 추측해서 만들지 않는다.
- 그래픽 갱신은 실제 복구가 발생한 경우에만 수행한다.
- 예외를 광범위하게 삼키거나 전체 저장 로딩 예외를 무시하는 패치를 추가하지 않는다.

## 알려진 제한 / 미검증 사항

- 실제 RimWorld 1.7 게임 DLL과 Harmony DLL을 이용한 컴파일 및 게임 로딩 테스트는 아직 하지 않았다.
- Harmony 패치 대상과 Reflection 필드명이 현재 1.7 참조 소스와 일치하는지 확인했지만, 실행 중인 게임 어셈블리에서 검증은 필요하다.
- 모드 제거로 Def 또는 그래픽 리소스 자체가 사라진 문제는 해당 Def/리소스를 제공하는 모드를 복구해야 한다.
- 의복 아이템이 세이브 데이터에서 실제로 누락된 경우, 아이템의 품질/내구도/바이오코드 등을 안전하게 재구성할 수 없다.
