---
name: test-scenarios
description: 이슈 하나를 구현하기 전에 시그니처(클래스·메서드·프로퍼티, 실패 동작)를 먼저 정해 승인받고, 이슈의 완료 조건으로 정상·경계·예외 테스트 시나리오를 뽑아 docs/features/{기능}/issue-{N}.md에 남긴다. 구현·테스트 코드는 쓰지 않는다. "/test-scenarios 1", "이슈 1 시나리오 뽑아 줘", "시그니처 먼저 정하자"처럼 issues.md의 이슈를 구현하기 직전에 쓴다.
argument-hint: "<이슈 번호> 또는 <기능> <이슈 번호>"
---

# test-scenarios

`docs/features/{기능}/issues.md`의 이슈 하나를 구현하기 전에, 무엇을 만들지(시그니처)를 먼저 정하고 그 시그니처로 확인할 것(테스트 시나리오)을 뽑는다. 결과는 `docs/features/{기능}/issue-{N}.md` 한 파일이다. 다음 단계에서 이 시나리오를 실패하는 테스트로 바꾼다. 이 스킬은 그 앞까지만 한다.

입력: `$ARGUMENTS`

## 원칙

- **구현 코드와 테스트 코드는 쓰지 않는다.** 시그니처는 본문 없는 선언으로만, 시나리오는 글로만 적는다. `Assets/` 아래 파일은 만들거나 고치지 않는다.
- **두 곳에서 멈춘다.** 시그니처 승인(2단계)과 시나리오 승인(7단계)이다. 멈춘다는 것은 결과를 보여 주고 응답을 질문 하나로 끝낸 뒤, 다음 단계의 파일을 쓰지 않는 것이다. 승인을 받기 전에는 issue-{N}.md에 그 내용을 적지 않는다.
- **이름과 구조는 사람이 정한다.** 너는 시그니처를 제안하고 이유를 댄다. 사람이 고치라고 하면 고쳐 다시 보여 준다.
- **기존 패턴을 따른다.** 아래 "기존 패턴"에 맞추고, 어긋나는 곳이 있으면 왜 어긋나는지 적는다.
- **EditMode 테스트와 「Play로 확인」만 쓴다.** GitHub Issues, PR, E2E 테스트는 쓰지 않는다.
- 사용자에게 보이는 글과 문서는 한국어로 쓴다. 코드 이름·경로는 원문 그대로 둔다.

## 0단계. 입력 해석

`$ARGUMENTS`에서 기능과 이슈 번호를 찾는다.

- `1`, `#1`: 이슈 번호만 있다. `docs/features/*/issues.md`가 하나면 그 기능으로 정한다. 여럿이면 `AskUserQuestion`으로 기능을 묻는다.
- `attendance 1`: 기능과 이슈 번호가 함께 있다.
- 비어 있거나 숫자가 없으면, issues.md의 순서 표를 보여 주고 이슈 번호를 묻는다.
- issues.md에 그 번호(`## #N`)가 없으면, 있는 이슈 목록을 보여 주고 다시 묻는다.
- `issue-{N}.md`가 이미 있으면 읽는다. 시그니처가 승인되어 있으면 "시그니처부터 다시 정할지, 시나리오부터 이어 갈지"를 묻는다.

## 먼저 읽을 것

1. `docs/features/{기능}/issues.md`의 `## #N` 절 전체: 설명, 만들 것, 완료 조건([EditMode]와 Play로 확인). 앞 번호 이슈의 "만들 것"도 읽어, 이 이슈가 무엇 위에 쌓이는지 안다.
2. `docs/features/{기능}/prd.md`: ADR(특히 구조 결정과 실패 처리), 용어 정의(코드 이름).
3. `docs/features/{기능}/spec.md`: 규칙 표, 엣지 케이스 표, 구조 절.
4. 앞 이슈의 `issue-{M}.md`가 있으면: 이미 승인된 시그니처. 이번 이슈는 그것을 쓰거나 넓힌다.
5. `CLAUDE.md`의 코드 규칙: 이름 규칙(PascalCase, `_camelCase`, `I` 접두어), `[SerializeField] private`, 조기 반환, Manager는 UI를 모르고 event(Action)로 알린다.
6. 지금 코드: "만들 것"에 나온 클래스가 이미 있으면 그 파일. 기존 패턴 파일(아래).

## 기존 패턴

시그니처는 이 저장소의 Upgrade 구조를 기준으로 맞춘다. 파일을 열어 지금 모양을 확인한 뒤 따른다.

| 패턴 | 파일 | 따를 점 |
| --- | --- | --- |
| 기획 값 한 줄 | `Assets/01_Script/Outgame/Upgrade/4.Domain/UpgradeSpec.cs` | `[Serializable]` 클래스. `[SerializeField] private _camelCase` 필드와 읽기 전용 프로퍼티만 둔다. 플레이 상태(레벨 등)는 담지 않는다. |
| 기획 값 테이블 | `Assets/01_Script/Outgame/Upgrade/4.Domain/UpgradeSpecTableSO.cs` | `ScriptableObject`. `[CreateAssetMenu(fileName = "...", menuName = "CapybaraClicker/...")]`, `[SerializeField] private List<T> _items`, `public IReadOnlyList<T> Items => _items;`. 에셋은 `Assets/07_Data`에 둔다. |
| 엔티티 | `Assets/01_Script/Outgame/Upgrade/4.Domain/Upgrade.cs` | 기획 값과 상태를 함께 든다. 생성자가 인자를 검증해 예외를 던진다. 상태 변경은 `bool TryXxx()`로, 할 수 없으면 바꾸지 않고 `false`를 돌려준다. 계산 값은 읽기 전용 프로퍼티(`Cost`, `Effect`, `IsMaxLevel`)다. |
| 읽기 전용 약속 | `Assets/01_Script/Outgame/Upgrade/4.Domain/IReadOnlyUpgrade.cs` | UI·UseCase에는 읽기 전용 인터페이스로 내준다. 상태 변경은 Manager의 `TryXxx`로만 한다. |
| 저장 약속 | `Assets/01_Script/Outgame/Upgrade/4.Domain/IUpgradeRepository.cs`, `5.Repository/PlayerPrefsUpgradeRepository.cs` | 인터페이스는 `4.Domain`, PlayerPrefs 구현은 `5.Repository`. 키 앞에 이메일을 붙인다. 깨진 값은 예외 없이 기본값으로 불러온다. |
| 창구 | `Assets/01_Script/Outgame/Upgrade/3.Manager/UpgradeManager.cs` | `SingletonBehaviour<T>`, 초기화는 `OnAwake`. 테이블이 없거나 잘못되면 `InvalidOperationException`. 바뀌면 `event Action<T>`로 알린다. `Get`은 읽기 전용 인터페이스를 돌려준다. |
| 시나리오 | `Assets/01_Script/Outgame/Upgrade/2.UseCase/PurchaseUpgradeUseCase.cs` | 여러 도메인이 협력하는 일. `bool CanExecute(...)`와 `Execute(...)`. 실행하지 못하면 `false`(또는 실패 결과)를 돌려준다. |

기능이 서비스 구조를 골랐다면(prd.md ADR) Account·Attendance의 `I{기능}Service`/`Local{기능}Service`, 불변 스냅샷, `{기능}{동작}Result`(성공 여부 + 실패 이유 enum) 패턴도 함께 따른다. 예: `Assets/01_Script/Outgame/Attendance/4.Domain/IAttendanceService.cs`, `AttendanceClaimResult.cs`.

### 실패를 나타내는 방법

| 상황 | 나타내는 방법 | 예 |
| --- | --- | --- |
| 만들 때 인자가 잘못됨(null, 범위 밖, 개수 틀림) | 생성자에서 예외. `ArgumentNullException`, `ArgumentOutOfRangeException`, `ArgumentException`. 메시지는 한국어 | `new Upgrade(spec, -1)` → `ArgumentOutOfRangeException` |
| 지금 상태에서 할 수 없음(최대 레벨, 이미 받음, 잔액 부족) | 예외 없이 `false` 또는 실패 결과(이유 enum 포함). 상태는 바뀌지 않는다 | `TryLevelUp()` → `false`, `ClaimAsync()` → `Fail(AlreadyClaimed)` |
| 인스펙터 설정 누락·잘못(테이블 없음, 종류 겹침) | `OnAwake`에서 `InvalidOperationException` | UpgradeManager의 테이블 검사 |
| 저장된 값이 깨짐 | 예외 없이 기본값으로 불러옴 | 음수 칸 수 → 0 |
| 로그인하지 않음(저장소·서비스 없음) | 경고하고 LoginScene. 동작은 실패 결과 또는 저장하지 않음 | `Fail(NotLoaded)` |

## 1단계. 시그니처 정하기

이슈의 "만들 것"과 완료 조건을 만족하는 데 필요한 타입만 정한다. 이 이슈에 필요 없는 멤버는 넣지 않는다(뒤 이슈에서 더한다).

타입마다 다음을 정한다.

- **파일 자리**: `Assets/01_Script/{Outgame|UI|Ingame}/{기능}/{번호 폴더}/{이름}.cs`. 번호 폴더는 2.UseCase, 3.Manager, 4.Domain, 5.Repository다. UI는 `Assets/01_Script/UI/{기능}/`.
- **상태**: 새로 / 기존(그대로) / 기존(변경). 기존 코드가 있으면 지금 선언을 읽고, 바뀌는 멤버만 표시한다.
- **선언**: 클래스·인터페이스·enum·struct·ScriptableObject 종류, 상속·구현, 클래스 한 줄 주석.
- **멤버**: 생성자, 메서드, 프로퍼티, 이벤트, 직렬화 필드. 이름, 매개변수(타입·이름), 반환 타입, 접근 제한자. 본문은 쓰지 않고 `;`로 끝낸다.
- **실패하는 경우**: 멤버마다 어떤 때 무엇을 돌려주거나 어떤 예외를 던지는지. 위 "실패를 나타내는 방법"을 따른다.
- **테스트 경로**: 이 타입을 EditMode에서 어떻게 만드는가(생성자에 무엇을 넣는가, 시계·저장소를 어떻게 주입하는가). 주입할 수 없어 EditMode로 확인하지 못하는 타입(MonoBehaviour 싱글톤, UI)은 그렇다고 적는다.
- **테스트 파일**: EditMode로 확인하는 타입마다 테스트 파일 자리를 정한다. 자리는 `Assets/01_Script/Tests/Editor/{기능}/{타입}Tests.cs`이고, 이미 있으면 그 파일에 더한다(상태: 새로 / 기존에 더함). 다음 단계(tdd-red)가 이 표를 보고 테스트를 쓴다.

## 2단계. 시그니처 승인 (멈춤 ①)

정한 시그니처를 아래 "issue-{N}.md 형식"의 「1. 시그니처」 모양 그대로 보여 준다. 추천 이유(어느 패턴을 따랐는지, 왜 이 실패 방식인지)를 짧게 덧붙인다. 그리고 **멈춘다.** "이 시그니처로 확정할까요?"로 끝낸다.

- 고칠 곳을 받으면 고쳐 다시 보여 주고 다시 묻는다.
- 승인을 받기 전에는 issue-{N}.md를 만들지 않는다.

## 3단계. 시그니처 적기

승인된 시그니처를 `docs/features/{기능}/issue-{N}.md`의 위쪽(「1. 시그니처」)에 적는다. 머리 표의 상태를 "시그니처 승인됨"으로 둔다.

## 4단계. 테스트 시나리오 뽑기

승인된 시그니처의 멤버마다, 그리고 이슈의 [EditMode] 완료 조건마다 시나리오를 뽑는다.

### 형식

```
- [ ] [정상] 대상 — 조건이면 기대 동작이다
```

- **대상**은 `타입.멤버`로 쓴다(예: `Attendance.TryClaim`, `LocalAttendanceService.ClaimAsync`, `AttendanceSnapshot 생성자`).
- **조건**에는 상태와 입력을 구체적인 값으로 적는다(예: "오늘 1일차를 받았고 같은 날 23시 59분에 다시 받으면"). 다음 단계에서 이 글이 테스트 메서드 이름이 되므로, 음수는 「-1」 대신 「음수」로, 괄호·점 같은 기호 없이 쓴다.
- **기대 동작**은 확인할 수 있는 결과 하나로 적는다(예: "`false`를 돌려주고 받은 칸 수는 1 그대로다"). 한 줄에 확인할 동작이 둘 넘으면 나눈다.
- 체크박스(`- [ ]`)는 다음 단계에서 테스트로 바꿀 때 체크한다. 지금은 모두 비운다.
- 테스트 코드나 테스트 메서드 이름은 쓰지 않는다.

### 정상 / 경계 / 예외

| 구분 | 뽑는 것 | 예 |
| --- | --- | --- |
| [정상] | 이슈가 만들려는 주된 흐름. 완료 조건의 기본 경우 | 기록이 없을 때 받으면 1일차 보상을 돌려준다 |
| [경계] | 값·시간·개수의 끝과 바뀌는 지점. 0, 1, 최대, 최대+1, 한 바퀴 끝, 자정 직전·직후, 빈 목록, 같은 날의 마지막 시각 | 7일차를 받은 날은 7칸 모두 받은 칸이다, 23시 59분에 다시 받으면 실패한다 |
| [예외] | "실패하는 경우"에 적은 것 전부. 잘못된 생성 인자의 예외, 할 수 없는 상태의 `false`·실패 결과, 깨진 저장값 | 칸 수가 음수면 `ArgumentOutOfRangeException`을 던진다 |

- "실패하는 경우"에 적은 줄마다 [예외] 시나리오가 하나 이상 있어야 한다.
- EditMode로 만들 수 없는 타입(MonoBehaviour 싱글톤의 `OnAwake`, UI)의 동작은 시나리오로 뽑지 않고 6단계의 「Play로 확인」으로 보낸다.

## 5단계. 시나리오 적기

뽑은 시나리오를 issue-{N}.md의 아래쪽(「2. 테스트 시나리오」)에 [정상], [경계], [예외] 순서로 적는다.

## 6단계. 완료 조건과 대조

issues.md에서 이 이슈의 완료 조건을 한 줄씩 대조해 issue-{N}.md의 「3. 완료 조건 대조」 표에 적는다.

- **[EditMode] 완료 조건**: 그것을 확인하는 시나리오를 표에 잇는다. 이은 시나리오가 없으면 시나리오를 더하고(5단계 형식), 표에 "더함"이라고 적는다. 완료 조건에 기존 테스트 이름이 붙어 있으면 표에 함께 적는다.
- **Play로 확인 완료 조건**: 시나리오로 만들지 않는다. 「4. Play로 확인」에 Given-When-Then 그대로 체크박스(`- [ ]`)를 붙여 옮겨 적는다.
- 반대로, 완료 조건과 닿지 않는 시나리오가 있으면 표 아래에 "완료 조건 밖 시나리오"로 모아 적는다(대개 [경계]·[예외]다). 지우지 않는다.

## 7단계. 시나리오 승인 (멈춤 ②)

시나리오 수(정상·경계·예외 각각), 대조 결과(더한 시나리오, Play로 옮긴 조건 수), 완료 조건 밖 시나리오를 요약해 보여 주고 **멈춘다.** "이 시나리오로 확정할까요?"로 끝낸다.

- 고칠 곳을 받으면 issue-{N}.md를 고치고 다시 묻는다.
- 승인을 받으면 머리 표의 상태를 "시나리오 승인됨"으로 바꾸고 마친다. 실패하는 테스트로 바꾸는 일은 이 스킬에서 하지 않는다. 다음 단계로 진행할지는 사람이 따로 요청한다.

## issue-{N}.md 형식

~~~markdown
# 이슈 #{N} {이슈 제목}

| 항목 | 내용 |
| --- | --- |
| 상태 | 시그니처 승인 대기 / 시그니처 승인됨 / 시나리오 승인됨 |
| 기준 문서 | [issues.md](issues.md), [prd.md](prd.md), [spec.md](spec.md) |
| 앞 이슈 | [issue-{N-1}.md](issue-{N-1}.md) (없으면 "없음") |

## 1. 시그니처

### 파일

| 파일 | 종류 | 상태 | 하는 일 |
| --- | --- | --- | --- |
| `Assets/01_Script/Outgame/{기능}/4.Domain/{이름}.cs` | class | 새로 | 한 줄 설명 |

### {타입 이름}

```csharp
// {무엇을 하는 타입인지 한 줄}
public class {이름}
{
    public {이름}({타입} {매개변수});
    public {타입} {프로퍼티} { get; }
    public bool Try{동작}({타입} {매개변수});
}
```

| 멤버 | 실패하는 경우 |
| --- | --- |
| 생성자 | {매개변수}가 ~면 `ArgumentOutOfRangeException` |
| `Try{동작}` | ~면 바꾸지 않고 `false` |

테스트 경로: {EditMode에서 어떻게 만드는가, 또는 Play로만 확인}

### 테스트 파일

| 테스트 파일 | 대상 타입 | 상태 |
| --- | --- | --- |
| `Assets/01_Script/Tests/Editor/{기능}/{타입}Tests.cs` | {타입} | 새로 / 기존에 더함 |

## 2. 테스트 시나리오

### 정상
- [ ] [정상] 대상 — 조건이면 기대 동작이다

### 경계
- [ ] [경계] 대상 — 조건이면 기대 동작이다

### 예외
- [ ] [예외] 대상 — 조건이면 기대 동작이다

## 3. 완료 조건 대조

| 완료 조건 ([EditMode]) | 시나리오 | 비고 |
| --- | --- | --- |
| Given ~, When ~, Then ~. | [정상] 대상 — … | 기존 테스트: `클래스.이름` / 더함 |

완료 조건 밖 시나리오:
- [경계] 대상 — …

## 4. Play로 확인

- [ ] Given ~, When ~, Then ~.
~~~
