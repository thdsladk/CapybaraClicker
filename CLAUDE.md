# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

이 파일은 이 저장소에서 작업하는 Claude Code에게 프로젝트 규칙을 알려 준다. Codex·Antigravity는 AGENTS.md를 거쳐 이 파일을 읽으므로, 규칙은 이 파일에만 더한다.

## 게임

세로 화면(1080×2400) 2D 클리커다. 카피바라를 눌러 골드를 벌고, 골드로 업그레이드를 산다. Unity 6000.3.22f1과 URP 2D Renderer를 기준으로 하며, 씬은 Assets/00_Scene/GameScene.unity 하나다.

## 범위

- 만드는 것: 카피바라 클릭, 오리 자동 공격, 골드와 젬, 손맛 연출과 대미지 플로터, 업그레이드 5종, 이메일 로그인과 회원가입, 출석체크 7칸, 룰렛(하루 3번 무료, 6칸, 잭팟), 게임 서버 저장, 이펙트·대미지 숫자 재사용(LeanPool)
- 만들지 않는 것: 피버, 동료 3종과 동료 탭, 상점·결제·광고, 퀘스트, 랭킹·공지·펀챗, 소셜 로그인, 보너스 카피바라, 통계 화면
- 요청에 없는 기능은 추가하지 않는다.

## 용어

| 기획의 말 | 코드 이름 |
| --- | --- |
| 카피바라 | Capybara |
| 오리의 자동 공격 | AutoClicker |
| 골드·젬 | CurrencyType.Gold, CurrencyType.Gem |
| 재화 | Currency |
| 클릭 파워·자동 파워 | ClickPower, AutoPower |
| 업그레이드 | UpgradeType, UpgradeSpec |
| 계정 | Account, PlayerId |
| 출석 | AttendanceManager |

## 파일 자리

- 새 에셋은 Assets 아래의 기존 번호 폴더에 둔다. 스크립트는 Assets/01_Script, 기획 값은 Assets/07_Data에 둔다.
- 번호 폴더: 00_Scene(씬), 01_Script(스크립트), 02_Prefab(프리팹), 03_Sprite(그림), 04_Animation(애니메이션), 05_Audio(소리), 06_Font(폰트), 07_Data(기획 값). Assets/TextMesh Pro는 TMP 셰이더가 들어 있으므로 지우지 않는다.
- 프리팹은 Assets/02_Prefab의 Ingame(Stage, Capybara, Duck, DamageFloater)과 UI(HUD, UI_UpgradeItem, UI_Login, UI_AttendancePopup)로 나눈다. Assets/04_Animation의 클립과 Animator Controller는 요청 없이 고치지 않는다.
- GameScene의 Hierarchy는 --- Manager ---, --- Click ---, --- Game ---, --- UI --- 네 묶음이다. 새 오브젝트도 맞는 묶음 아래에 둔다. Main Camera와 Global Light 2D는 묶음 밖에, BGM은 Manager 아래에, EventSystem은 UI 아래에 있다.
- Stage, Capybara, Duck 프리팹은 --- Game --- 아래에 있다. Capybara의 루트에 Box Collider 2D가 있고 자식 Visual에 Sprite Renderer와 Animator가 있다.
- Unity가 생성한 파일과 폴더(*.csproj, *.sln, Library, Temp, Logs, UserSettings)는 손으로 고치지 않는다. 씬·프리팹 수정과 에셋 이동은 Unity Editor에서 하고 .meta 파일은 에셋과 함께 관리한다.

## 인게임 구조

Assets/01_Script/Ingame·UI의 클래스 구성, 맞을 때의 흐름, 피드백 규칙은 .claude/rules/Ingame.md에 있다. Claude Code는 그 두 폴더의 파일을 다룰 때만 이 규칙을 읽는다.

## UI

- 제공 UI 프리팹과 자식 이름을 그대로 사용한다. 코드로 UI를 새로 만들지 않는다.
- uGUI와 TextMeshPro를 사용한다. 기본 TMP 글꼴 대신 Assets/06_Font의 LilitaOne SDF와 ONE-Mobile-POP SDF 에셋을 쓰고 세로 화면에서 배치를 확인한다.

## 입력

- 신형 Input System만 쓴다. 누름은 Pointer.current로 받고 Input.GetMouseButtonDown은 쓰지 않는다.
- 액션 파일은 Assets/Settings/InputSystem_Actions.inputactions다. uGUI의 EventSystem에는 InputSystemUIInputModule을 쓴다.

## 코드 규칙

Microsoft .NET 코딩 컨벤션을 따른다.

| 대상 | 규칙 | 예 |
| --- | --- | --- |
| 클래스·메서드·프로퍼티·이벤트 | PascalCase | Capybara, Hit, ClickPower |
| private 필드 | _camelCase | _clickPower |
| 매개변수·지역 변수 | camelCase | damage |
| const·static readonly | PascalCase | MaxLevel |
| 인터페이스 | I + PascalCase | IFeedback |
| 들여쓰기 | 공백 4칸 | |
| 중괄호 | 새 줄에서 연다 | |

Unity에서 더 지키는 것:

- 인스펙터로 내보낼 필드는 [SerializeField] private _camelCase로 쓴다. public 필드를 쓰지 않는다.
- Awake, Update 같은 Unity 메서드에도 private을 적는다.
- 코드에 한국어 주석을 단다. 클래스 위에 무엇을 하는 클래스인지 한 줄, 메서드 안에는 단계마다 한 줄을 적는다.
- 함수는 재사용할 때만 나눈다. 한 곳에서만 쓰는 코드는 따로 빼지 않고, 과도한 추상화(불필요한 인터페이스·래퍼·계층)를 만들지 않는다. 나누더라도 호출 깊이는 1~2단계까지만 둔다.
- 함수마다 조기 반환을 기본으로 쓴다. 처리하지 않을 조건(null, 입력 없음, 조건 불충족)은 함수 앞부분에서 `return`으로 먼저 걸러 중첩을 줄인다. if-else로 감싸는 편이 확실히 더 읽기 쉬울 때만 예외로 한다.
- Manager는 UI를 모른다. Manager는 UI 클래스를 참조하거나 부르지 않고, 값이 바뀌면 event(Action)로 알리기만 한다. UI가 그 event를 구독하고 해제한다.

## 명령

모두 프로젝트 루트에서 실행한다. Unity 명령은 GameScene을 연 에디터가 켜져 있어야 한다.

| 하는 일 | 명령 |
| --- | --- |
| 코드 규칙 검사 (pre-commit과 같음) | `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn` |
| 서식·이름 위반 자동 수정 | `dotnet format Tools/Lint/Lint.csproj --severity warn` |
| 에디터 연결 상태 (`ready`면 정상) | `unity status` |
| 다시 컴파일하고 오류 보기 | `unity recompile` |
| Console 기록 읽기 | `unity command console get` |
| 테스트 실행 (아직 테스트 없음) | `unity test --mode EditMode` · 하나만: `--filter <이름>` |
| 새로 받은 저장소에 훅 연결 | `dotnet tool restore` 다음 `dotnet husky install` |

Claude Code에서는 같은 일을 unity-editor-mcp 도구(console get, script recompile)로 한다. 둘 다 에디터 안의 Pipeline 패키지(com.unity.pipeline)로 연결된다.

## 검사

- 커밋할 때 Git 훅(Husky.Net, .husky/)이 검사한다. 훅은 .gitattributes에 따라 LF 줄바꿈을 유지한다.
- pre-commit은 위의 코드 규칙 검사를 돌린다. 검사 기준은 .editorconfig이고, 대상은 Tools/Lint/Lint.csproj가 묶는 Assets/01_Script/**/*.cs뿐이다. Unity가 만드는 *.csproj는 쓰지 않는다.
- commit-msg는 `type: 설명` 형식(Conventional Commits)을 검사한다. type: feat, fix, refactor, asset, docs, test, chore (그 밖에 build, ci, perf, revert, style 허용).
- 훅은 형식만 본다. 컴파일 오류는 Unity Console로 따로 확인한다.

## 작업 방식

- 요청받은 범위 밖의 파일을 고치지 않는다.
- 코드를 고친 뒤에는 Console에 컴파일 오류가 없는지 확인한다. unity-editor-mcp(Unity CLI)로 Console을 읽고 다시 컴파일해 확인한다.
- 작업 브랜치를 따로 만들지 않는다. main에서 바로 작업하고, 커밋과 푸시도 main에 한다. 커밋·푸시는 요청받았을 때만 한다.
