# Lilly Pawn Load Recovery

RimWorld 1.7 전용 Pawn 로딩 복구 모드.

## 목적

세이브 로딩 중 사라진 참조와 일부 누락된 Pawn tracker 데이터를 제한적으로 정리한다. 로딩 오류를 전부 숨기거나 Pawn 데이터를 초기화하는 모드가 아니다.

## 기능

1. **Thought_Memory의 누락 Pawn 참조 처리**
   - `Thought_Memory`를 현재 Scribe 부모로 하여 Pawn 참조를 해석하는 경우에만 적용한다.
   - 참조 대상이 실제로 존재하지 않으면 해당 참조만 `null`로 처리한다.
   - 전투로그, Pawn tracker, 다른 저장 데이터의 Pawn 참조는 변경하지 않는다.

2. **상대 Pawn이 사라진 사회적 기억 정리**
   - 로딩 후 `Thought_MemorySocial`의 `otherPawn`이 null인 항목만 제거한다.
   - 일반 기억이나 정상적인 사회적 기억은 유지한다.

3. **사라진 ThinkNode 연결 정리**
   - `Job`의 저장된 think-node key가 현재 `ThinkTreeDef`에서 더 이상 발견되지 않을 때만 해당 key와 노드 연결을 비운다.
   - 작업 자체, 작업 대상, 작업 큐를 삭제하지 않는다.

4. **Pawn 외형 기본값 복구**
   - `Pawn_StoryTracker`의 `bodyType`이 로딩 후에도 null일 때만 성별/발달 단계에 맞는 기본값을 지정한다.
   - HairDef와 HeadTypeDef는 바닐라의 기존 PostLoadInit 복구 동작을 유지한다. 유효한 Def가 전혀 없는 경우 임의 Def를 만들어내지 않는다.

5. **의복 Tracker 복구**
   - `Pawn_ApparelTracker`에 의복 소유 컨테이너가 누락된 경우에만 빈 컨테이너를 생성한다.
   - 세이브에 존재하지 않는 의복 아이템을 재생성하거나 품질·내구도·바이오코드를 추측하지 않는다.

6. **그래픽 갱신**
   - 외형/의복 복구가 발생하면 Pawn renderer의 그래픽 캐시를 무효화한다.

각 기능은 모드 설정에서 개별적으로 끌 수 있다. 기본값은 모두 켬.

## 확인된 한계

- `Could not resolve reference ... Thought_MemorySocial`은 누락된 상대 Pawn 참조다. 이 참조는 해당 기억의 상대를 복구하지 못한다는 뜻이지, Pawn의 머리카락이나 의복 로딩이 중단되었다는 증거는 아니다.
- `Could not find think node with key ...`는 저장 당시 Job이 사용하던 AI think-tree 노드를 현재 로드된 트리에서 찾지 못했다는 뜻이다. 이 모드는 잘못된 연결만 해제하며 작업 자체를 삭제하지 않는다.
- 모드 제거로 Apparel Def, HairDef, HeadTypeDef, BodyTypeDef 또는 그래픽 텍스처가 사라진 경우 원본 데이터를 자동으로 복원할 수 없다. 해당 Def/리소스를 제공하던 모드를 복구하는 것이 우선이다.
- Pawn tracker의 ExposeData에서 다른 모드가 예외를 발생시키는 문제까지 일반적으로 복구할 수는 없다. 해당 예외의 원인 모드를 찾아 수정해야 한다.

## 설치 및 빌드

1. 이 저장소를 `RimWorld/Mods/Lilly.PawnLoadRecovery`에 둔다.
2. `Build.bat`을 실행한다.
3. `Assemblies/Lilly.PawnLoadRecovery.dll` 생성 여부를 확인한다.
4. 게임에서 모드를 활성화한다.

빌드 환경은 RimWorld 1.7, .NET SDK 10, Harmony 3.0이다. `Assembly-CSharp.dll`과 `UnityStubs.dll`은 RimWorld 게임 루트에서 참조한다. Harmony는 Workshop `2009463077/1.7/Assemblies/0Harmony.dll`을 참조한다. 경로는 모드 위치 기준 상대경로로 계산하며 `RimWorldWin64_Data/Managed`와 `UnityEngine.CoreModule.dll`을 사용하지 않는다.

공통 개발 규칙: [RimWorldModBase README](https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD)
