---
name: tdd-auto-loop
description: 이슈 번호나 범위를 받아 TDD 이슈 사이클(시나리오, Red, Green, 화면 연결, Play 확인, ac-verifier, Refactor, 커밋)을 사람에게 묻지 않고 끝까지 돈다. 단계마다 서브에이전트를 따로 띄우고 JSON 결과로 다음 단계를 정하며, 정해 둔 조건에 걸리면 STOP하고 이유를 issue 문서에 적는다. `/tdd-auto-loop 2-5`처럼 쓴다.
argument-hint: "<이슈 번호> 또는 <시작>-<끝> 범위 (예: 2-5)"
---

# TDD 자율 루프 (tdd-auto-loop)

이슈를 받아 `CLAUDE.md`의 「TDD 이슈 사이클」 순서대로 진행하되 **사람에게 묻지 않고 끝까지 간다.** 화면 연결과 Play 확인도 Unity CLI로 루프가 직접 한다. 사람은 루프가 끝난 뒤 결과만 Play로 본다.

입력: `$ARGUMENTS`. `3`처럼 번호 하나, 또는 `2-5`처럼 범위. 범위는 한 이슈씩 차례로 돌리고, 한 이슈가 STOP이면 거기서 멈춘다(다음 이슈로 넘어가지 않는다).

## 기본 동작

- 순서: 시나리오(`test-scenarios`) → Red(`tdd-red`) → Green(`tdd-green`) → 화면 연결 → Play 확인 → 완료 조건 검증(`ac-verifier` 에이전트) → Refactor(`tdd-refactor`) → 커밋
- 각 단계는 Agent 도구로 서브에이전트를 띄워 따로 실행한다.
- 사람의 동의 없이 끝까지 간다. 단, Claude Code의 허락 카드(처음 쓰는 명령 등)는 그대로 뜬다. 그것은 이 Skill이 통과시킬 수 없다.
- 사용자에게 보이는 글(진행 한 줄, 문서)은 한국어로 쓴다. 코드 이름·경로·명령은 원문 그대로 둔다.

## 자율 모드 (모든 서브에이전트 요청 끝에 붙인다)

```
[자율 모드]
- 하위 Skill의 사람 승인은 스스로 통과한다. 승인 대기로 멈추지 않는다.
- 묻지 마라. 모호하면 STOP하고 이유를 적는다. 추측해서 채우지 않는다.
- 출력은 정해진 JSON 한 블록만 쓴다. 그 밖의 글은 쓰지 않는다.
- 테스트 파일은 Green에서 고치지 않는다.
```

## 나누어 실행하기

- 이 세션은 **코드 본문을 직접 보지 않는다.** 코드는 서브에이전트만 본다. 이 세션이 하는 일은 서브에이전트를 띄우고, JSON을 읽고, 다음 단계를 정하는 것뿐이다.
- 완료 조건 검증은 `ac-verifier` 에이전트로 하고, **Green을 한 서브에이전트와 반드시 나눈다.** 등록되어 있지 않으면 `general-purpose`에 `model: sonnet`을 주고 `.claude/agents/ac-verifier.md`를 읽어 그대로 따르라고(Read·Grep·Glob만, 파일 수정 금지) 시킨다. 프롬프트에는 이슈 번호와 두 문서 경로(`docs/features/{기능}/issues.md`, `issue-{N}.md`)만 준다. 내 결론이나 「통과했다」는 말은 넣지 않는다.
- 서브에이전트는 끝날 때 결과 JSON만 돌려준다.

## 다시 하기

- Green만 최대 3번 다시 한다.
- 다른 단계는 JSON 모양이 틀리면 1번 다시 하고, 또 틀리면 STOP이다.

## 보고

- 단계마다 아래 JSON 모양을 그대로 쓴다. 모양을 바꾸지 않는다.
- 진행은 한 줄로만 쓴다: `[Red] OK`, `[Green] STOP(3번 실패)`.

### 단계별 JSON 모양 (예시값)

시나리오:

```json
{"stage":"scenarios","status":"OK","scenarioCount":12,"alreadyWorking":6,"playChecks":5,"files":["docs/features/attendance/issue-3.md"],"stopReason":null}
```

Red:

```json
{"stage":"red","status":"OK","newTests":6,"failed":0,"passedFromStart":6,"failReasons":{"noImplementation":0,"behaviorMissing":0,"other":0},"testFiles":["Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs"],"fingerprints":{"Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs":"<git hash-object 값>"},"stopReason":null}
```

Green:

```json
{"stage":"green","status":"OK","attempt":1,"testsPassed":120,"testsFailed":0,"changedFiles":["Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs"],"testFilesTouched":false,"stopReason":null}
```

화면 연결:

```json
{"stage":"wire","status":"OK","connected":[{"target":"UI_AttendancePopup","field":"_claimButton","filled":true}],"saved":["Assets/02_Prefab/UI/UI_AttendancePopup.prefab"],"stopReason":null}
```

Play 확인:

```json
{"stage":"play","status":"OK","checks":[{"no":1,"result":"pass","observed":"골드 100 증가, 1일차 체크","capture":"docs/features/attendance/play/issue-2-1.png","consoleErrors":0}],"stopReason":null}
```

완료 조건 검증(`ac-verifier`의 ✅/⚠️/❌ 결과를 이 모양으로 바꿔 받는다):

```json
{"stage":"verify","status":"OK","editMode":[{"no":1,"verdict":"met","evidence":"AttendanceTests.xxx, Attendance.cs:42"}],"play":[{"no":1,"verdict":"met"}],"missing":[],"stopReason":null}
```

Refactor:

```json
{"stage":"refactor","status":"OK","changes":[{"file":"…cs","what":"중복 제거"}],"testsBefore":120,"testsAfter":120,"stopReason":null}
```

커밋:

```json
{"stage":"commit","status":"OK","hash":"abc1234","message":"feat: 출석 이슈 2 오늘 출석 보상 받기","files":["…"],"stopReason":null}
```

`status`는 `OK` 또는 `STOP`이다. `STOP`이면 `stopReason`에 단계와 이유를 적는다.

## 0단계 사전 점검

이슈마다 시작할 때 확인한다. 하나라도 아니면 STOP이다.

- `issues.md`에 그 이슈와 완료 조건이 있다. 기능 폴더는 `docs/features/*/issues.md`가 하나뿐이면 그것이고, 여럿이면 STOP이다(묻지 않는다).
- `git status`에 **커밋하지 않은 변경이 없다.** 앞 이슈를 이 루프가 방금 커밋했다면 비어 있어야 한다.
- Unity 에디터가 열려 있고 `unity status`가 `ready`다.
- 앞 이슈가 이 루프의 STOP이었다면 다음 이슈로 넘어가지 않는다.

## 1. 시나리오

서브에이전트에 `test-scenarios`를 시킨다. 시그니처와 시나리오 승인은 스스로 통과한다.

- 이미 구현되어 있어 처음부터 통과할 테스트는 시나리오 줄에 `이미 동작`이라고 **표시한다.** 표시하지 않은 시나리오는 Red에서 실패해야 한다.
- **STOP:** 시나리오가 5개보다 적다. 시그니처를 정할 수 없을 만큼 모호하다.

## 2. Red

서브에이전트에 `tdd-red`를 시킨다.

- 실패 이유를 「구현이 없어서」, 「있는 코드가 아직 그 일을 하지 않아서」, 그 밖(컴파일 오류, 테스트 준비 코드의 예외, 잘못된 Assert)으로 나눠 센다. 앞의 둘은 정상이고, **그 밖이 하나라도 있으면 STOP**이다.
- 처음부터 통과하는 테스트는 시나리오 단계에서 `이미 동작`으로 표시한 것만 허락한다. 표시하지 않았는데 통과하면 STOP이다.
- EditMode로 확인할 완료 조건이 없는 이슈는 Red와 Green을 건너뛰고 화면 연결로 간다.
- Red가 끝나면 테스트 파일마다 `git hash-object <파일>`로 지문을 남긴다(JSON의 `fingerprints`).
- **STOP:** 위 조건 위반, 기존 테스트가 새로 실패한다.

## 3. Green

서브에이전트에 `tdd-green`을 시킨다. 최대 3번.

- Green이 끝날 때마다 테스트 파일의 지문을 다시 구해 Red 때와 비교한다. **다르면 Green이 테스트 파일을 고친 것이므로 STOP이다.** 서브에이전트가 「테스트는 고치지 않았다」고 답해도 믿지 않고 파일로 확인한다.
- 테스트가 모두 통과하면 다음 단계로 간다. 실패하면 같은 서브에이전트가 아니라 새 서브에이전트에 실패 메시지를 주고 다시 시킨다.
- **STOP:** 3번 실패한다. 테스트를 고쳐야 통과한다고 한다. 지문이 다르다.

## 4. 화면 연결

서브에이전트에 시킨다. Green이 만든 코드를 씬과 프리팹에 잇는다. 버튼 이벤트, 비어 있는 Inspector 칸, 붙일 컴포넌트까지 한다. 시작 전에 `CLAUDE.md`와 `.claude/rules/`의 규칙을 읽게 한다(UI는 제공 프리팹과 자식 이름 그대로, 신형 Input System만).

- 칸은 `unity command component set_field`로 채우고, 씬은 `unity command scene save`, 프리팹은 `unity command prefab save_contents`로 저장한다.
- 채운 칸은 `unity command component get_fields`로 다시 읽어 **비어 있지 않은지** 확인한다.
- 코드를 고쳤으면 `unity recompile`과 Console 오류 확인, 코드 규칙 검사(`dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`)를 통과시킨다.
- 연결할 것이 없으면 `connected`를 빈 배열로 두고 OK로 간다.
- **STOP:** 연결 뒤 칸이 비어 있다. 컴파일 오류가 남는다.

## 5. Play 확인

서브에이전트에 시킨다. `issue-{N}.md`의 「Play로 확인」 완료 조건마다 볼 순서를 정하고 차례로 본다.

- 날짜나 저장값이 필요한 조건은 **기기 시계를 바꾸지 않고**, Play를 켜기 전에 `unity command script eval`로 PlayerPrefs 값을 바꿔 둔다.
- `unity command editor.playmode start`로 Play를 켠다. LoginScene에서 시작하면 시험 계정으로 로그인하는 것부터 한다(시험 계정은 프로젝트의 시드·예시 설정 파일에서 읽고, 값을 대화에 옮겨 적지 않는다).
- 버튼은 `script eval`로 `onClick`을 불러 누르고, 화면의 글과 값도 `script eval`로 읽는다.
- 조건마다 `unity command console get`으로 오류와 경고를 읽고, `unity command capture game_view`로 Game 화면을 `docs/features/{기능}/play/issue-{N}-{조건 번호}.png`에 남긴다.
- 끝나면 `unity command editor.playmode stop`으로 Play를 끈다. 테스트하려고 바꾼 PlayerPrefs 값은 원래대로 돌린다.
- **STOP:** Console에 오류가 난다. 기대한 값이 나오지 않는다.

## 6. 완료 조건 검증

`ac-verifier`를 띄운다(위 「나누어 실행하기」). 결과를 JSON으로 받는다.

- ⚠️·❌가 없으면 다음으로 간다.
- 빠진 곳이 있으면 EditMode 테스트로 확인할 수 있는 것은 **실패하는 테스트부터 더한다**(2단계로 돌아가 Red → Green → 필요하면 4·5단계 → 6단계 다시). 이 되돌림은 이슈마다 **1번만** 한다. 또 빠지면 STOP이다.
- 테스트로 확인할 수 없는 빠진 곳은 STOP이다.
- 「이슈 밖 제안」은 빠진 곳이 아니다. 끝 보고에 적기만 한다.
- **STOP:** 완료 조건이 맞지 않는다.

## 7. Refactor

서브에이전트에 `tdd-refactor`를 시킨다. 고칠 목록 승인은 스스로 통과하되, **동작이 바뀌는 항목과 테스트가 덮지 않는 항목은 고치지 않고** 알림으로 남긴다.

- **STOP:** 리팩터 뒤 테스트가 깨진다(그 항목은 되돌리게 한 뒤 STOP).

## 8. 커밋

서브에이전트 또는 이 세션이 직접 한다.

- 이번 이슈의 파일(코드, 씬, 프리팹, Play 확인 캡처, issue 문서)만 하나씩 지정해 `git add`한다. `git add -A`와 `git add .`는 쓰지 않는다.
- 씬을 저장할 때 바뀌는 글꼴 에셋(`LilitaOne SDF.asset`, `ONE-Mobile-POP SDF.asset`)은 넣지 않는다.
- 메시지는 `feat: 출석 이슈 N …` 꼴로 쓰고, 대화에 커밋 꼬리말 지침이 있으면 그대로 붙인다. 푸시하지 않는다.
- 커밋 뒤 `git status`가 이번 이슈 파일에 대해 깨끗한지 본다. 다음 이슈의 0단계가 이것에 기댄다.

## STOP

단계마다 위에 적은 STOP 조건에 걸리면:

1. `issue-{N}.md` 끝의 「자율 루프 STOP」 절에 **단계와 이유**를 적는다(절이 없으면 만든다). 코드나 테스트는 더 고치지 않는다.
2. 커밋하지 않는다.
3. **사람에게 묻지 않고 끝낸다.** 범위가 남아 있어도 다음 이슈로 가지 않는다.
4. 끝 보고에 `[멈춤] {단계}에서 멈췄다. 이유: … 다음: 사람이 …`를 쓴다.

STOP은 묻는 것이 아니다. 사람은 나중에 그 이유를 읽고 다음 일을 정한다.

## 끝날 때

이슈마다 아래를 남긴다(`issue-{N}.md` 끝 또는 최종 보고).

- 단계별 결과 표: 시나리오 · Red · Green · 화면 연결 · Play · 검증 · Refactor · 커밋 각각 OK/STOP/건너뜀
- Play 확인에서 본 것: 조건마다 결과와 캡처 경로
- 커밋 해시와 한 줄 메시지

마지막에 사람이 직접 Play로 한 번 눌러 봐야 할 곳을 적는다. 루프는 버튼을 코드로 눌렀으므로 화면을 직접 눌러야 드러나는 문제(UI 위를 눌러도 뒤의 카피바라가 맞는 일 등)가 남을 수 있다.

## 지켜야 할 것

- 요청 범위 밖의 파일을 고치지 않고, 요청에 없는 기능을 더하지 않는다.
- 테스트가 실패하면 테스트를 고치지 않고 STOP한다.
- 푸시하지 않는다. 브랜치를 만들지 않는다(main에서 작업한다).
