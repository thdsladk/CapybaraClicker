---
name: add-feedback
description: 카피바라가 맞을 때 재생되는 새 피드백 컴포넌트(IFeedback 구현체)를 추가한다. "피드백 추가", "타격 시 화면 흔들기", "대미지 숫자 띄우기"처럼 맞는 순간의 연출을 하나 더 만들 때 쓴다.
---

# add-feedback

IFeedback을 구현하는 새 피드백 컴포넌트를 `Assets/01_Script/Ingame/Feedback/<이름>Feedback.cs` 하나로 추가한다. 이 프로젝트에서 피드백은 이렇게 동작한다. Capybara.Hit()이 ClickInfo를 만들어 FeedbackContainer에 넘기고, FeedbackContainer는 자기와 자식에 붙은 IFeedback을 모두 재생한다. 그래서 새 피드백은 파일 하나를 만들어 오브젝트에 붙이기만 하면 된다.

## 먼저 읽을 것

1. `CLAUDE.md`: 코드 규칙, 범위, 파일 자리를 따른다.
2. `Assets/01_Script/Ingame/Feedback/IFeedback.cs`: 구현할 재생 메서드의 이름과 매개변수다. 지금은 `void Play(ClickInfo clickInfo)`이지만, 약속이 바뀌었을 수 있으니 이 파일에 적힌 대로 따른다.
3. `Assets/01_Script/Ingame/Feedback/FeedbackContainer.cs`: 피드백을 모으고 재생하는 방식이다.
4. 같은 폴더의 기존 피드백(`*Feedback.cs`): 필드 배치, 주석, Tween을 다루는 방식을 맞춘다.
5. ClickInfo를 쓴다면 `Assets/01_Script/Ingame/Click/ClickInfo.cs`: 쓸 수 있는 값은 `Damage`, `HitPosition`, `ClickType`이다.

## 작업 순서

1. **필요한 것 확인**: IFeedback의 재생 메서드가 넘겨주는 매개변수(ClickInfo의 값)만으로 새 연출을 만들 수 있는지 본다. 그리고 연출에 필요한 참조(SpriteRenderer, Camera, 프리팹 등)와 조절값(세기, 시간, 색 등)을 정리한다.
2. **멈출 조건 확인**: 연출을 만들려면 Capybara, FeedbackContainer, IFeedback, ClickInfo, GameManager, 기존 피드백 중 하나라도 바꿔야 할 수 있다. 예를 들어 ClickInfo에 없는 값이 필요하거나, 재생 메서드의 매개변수를 바꿔야 하는 경우다. 이럴 때는 **파일을 만들기 전에 멈추고** 무엇을 왜 바꿔야 하는지 사용자에게 알린 뒤 답을 기다린다.
3. **파일 하나만 만들기**: `Assets/01_Script/Ingame/Feedback/<이름>Feedback.cs` 하나만 만든다. 클래스 이름은 `<이름>Feedback`이고 `MonoBehaviour, IFeedback`을 상속한다. `.meta`는 Unity가 만든다.
4. **검사**
   - 서식: `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`을 돌린다. 위반이 새 파일에 있으면 고치고 다시 돌린다.
   - 컴파일: `unity status`가 `ready`이면 `unity recompile`로 다시 컴파일하고 `unity command console get --level error`로 Console을 확인한다. 연결이 없으면 컴파일하지 말고 "컴파일 미확인"으로 보고한다.

## 구현 규칙

- **연출만 한다.** 재생 메서드는 화면·소리 연출만 하고 골드나 게임 데이터를 바꾸지 않는다. 다른 피드백, Capybara, GameManager를 참조하지 않는다.
- **조절값**: 기본값을 둔 `[SerializeField] private` 필드로 두고, 관련 값끼리 `[Header("...")]`로 묶는다.
- **고정된 참조**: 같은 오브젝트의 컴포넌트, `Camera.main`처럼 바뀌지 않는 참조는 `Awake`에서 한 번만 찾아 둔다. 재생할 때마다 찾지 않는다.
- **Tween 다시 시작**: 같은 대상에 Tween을 다시 시작할 때는 먼저 `DOKill()`로 이전 Tween을 끊는다. 그리고 기준값(원래 위치·크기·색)으로 되돌린 뒤 시작해서, 연타해도 값이 밀리지 않게 한다. 기준값은 `Awake`에서 저장해 둔다.
- **필수 Inspector 칸**: 비어 있으면 조용히 건너뛰지 않는다. null 검사로 `return`하지 말고, 그대로 두어 오류로 드러나게 하거나 `Debug.LogError`로 어떤 칸이 비었는지 알린다. 선택 칸만 null일 때 건너뛴다.
- **씬과 프리팹은 건드리지 않는다.** 컴포넌트를 붙이고 칸을 연결하는 일은 사용자에게 안내만 한다.
- CLAUDE.md의 코드 규칙(이름, 중괄호, 한국어 주석, 조기 반환, 함수 분리 기준)을 지킨다. 클래스 위에 무엇을 하는 피드백인지 한 줄, 메서드 안에는 단계마다 한 줄씩 주석을 단다.

## 보고할 것

작업이 끝나면 아래를 알린다.

- **파일**: 새로 만든 파일 경로. 기존 파일은 바꾸지 않았다는 사실(바꿨다면 무엇을 왜 바꿨는지).
- **검사**: 서식 검사 결과, 그리고 Console을 확인했는지("오류 0개" 또는 "컴파일 미확인"과 그 이유).
- **붙이는 법**
  - 붙일 오브젝트: 예를 들어 `--- Game --- > Capybara`의 자식 `Visual`. FeedbackContainer가 있는 Capybara 루트나 그 자식이어야 재생된다.
  - 연결할 Inspector 칸과 넣을 값
  - ▶ Play에서 카피바라를 누르거나 오리가 때릴 때 보일 동작
